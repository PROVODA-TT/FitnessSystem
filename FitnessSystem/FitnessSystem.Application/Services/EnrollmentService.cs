using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Сервис для работы с записями на тренировки
/// </summary>
public class EnrollmentService : IEnrollmentService
{
    private readonly FitnessDbContext _context;

    public EnrollmentService(FitnessDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync()
    {
        return await _context.Enrollments
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ClientName = e.Client.User.FullName,
                TrainingSessionId = e.TrainingSessionId,
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}",
                TrainingSessionDate = e.TrainingSession.Date
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByClientIdAsync(int clientId)
    {
        return await _context.Enrollments
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .Where(e => e.ClientId == clientId)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ClientName = e.Client.User.FullName,
                TrainingSessionId = e.TrainingSessionId,
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}",
                TrainingSessionDate = e.TrainingSession.Date
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByTrainingSessionIdAsync(int trainingSessionId)
    {
        return await _context.Enrollments
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .Where(e => e.TrainingSessionId == trainingSessionId)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ClientName = e.Client.User.FullName,
                TrainingSessionId = e.TrainingSessionId,
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}",
                TrainingSessionDate = e.TrainingSession.Date
            })
            .ToListAsync();
    }

    public async Task<EnrollmentDto?> GetEnrollmentByIdAsync(int id)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            return null;

        return new EnrollmentDto
        {
            Id = enrollment.Id,
            ClientId = enrollment.ClientId,
            ClientName = enrollment.Client.User.FullName,
            TrainingSessionId = enrollment.TrainingSessionId,
            TrainingSessionInfo = $"{enrollment.TrainingSession.TrainingType.Name} - {enrollment.TrainingSession.Date:dd.MM.yyyy} {enrollment.TrainingSession.Time:hh\\:mm}",
            TrainingSessionDate = enrollment.TrainingSession.Date
        };
    }

    public async Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto dto)
    {
        return await EnrollClientAsync(dto.ClientId, dto.TrainingSessionId);
    }

public async Task<EnrollmentDto> EnrollClientAsync(int clientId, int trainingSessionId)
    {
        // Проверка существования клиента и тренировки
        var client = await _context.Clients.FindAsync(clientId);
        if (client == null)
            throw new ArgumentException("Client not found", nameof(clientId));

        var trainingSession = await _context.TrainingSessions
            .Include(ts => ts.Enrollments)
            .Include(ts => ts.TrainingType)
            .FirstOrDefaultAsync(ts => ts.Id == trainingSessionId);

        if (trainingSession == null)
            throw new ArgumentException("Training session not found", nameof(trainingSessionId));

        // Проверка на дублирование записи
        var existingEnrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.ClientId == clientId && e.TrainingSessionId == trainingSessionId);

        if (existingEnrollment != null)
            throw new InvalidOperationException("Вы уже записаны на эту тренировку.");

        // Проверка ограничения по количеству участников
        var activeCount = trainingSession.Enrollments.Count;
        if (activeCount >= trainingSession.MaxParticipants)
            throw new InvalidOperationException("Нет свободных мест.");

        // Проверка и списание посещения с абонемента
        var subscription = await GetActiveSubscriptionForSessionAsync(clientId, trainingSession.IsGroup);
        if (subscription != null)
        {
            if (subscription.RemainingVisits <= 0)
                throw new InvalidOperationException("У вас недостаточно посещений на абонементе.");

            subscription.RemainingVisits--;
        }

        var enrollment = new Enrollment
        {
            ClientId = clientId,
            TrainingSessionId = trainingSessionId
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();

        return await GetEnrollmentByIdAsync(enrollment.Id) ?? throw new Exception("Failed to create enrollment");
    }

    public async Task<bool> DeleteEnrollmentAsync(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);

        if (enrollment == null)
            return false;

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();
        return true;
    }

public async Task<bool> CancelEnrollmentAsync(int id, TimeSpan? minTimeBeforeStart = null)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.TrainingSession)
            .Include(e => e.Client)
            .ThenInclude(c => c.Subscriptions)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            return false;

        // Возвращаем посещение на абонемент
        var subscription = await GetActiveSubscriptionForSessionAsync(
            enrollment.ClientId, 
            enrollment.TrainingSession.IsGroup);
        
        if (subscription != null)
        {
            subscription.RemainingVisits++;
        }

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelEnrollmentByClientAndSessionAsync(int clientId, int trainingSessionId, TimeSpan? minTimeBeforeStart = null)
    {
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.ClientId == clientId && e.TrainingSessionId == trainingSessionId);

        if (enrollment == null)
            return false;

        return await CancelEnrollmentAsync(enrollment.Id, minTimeBeforeStart);
    }

    /// <summary>
    /// Получить активный абонемент клиента для записи на тренировку
    /// </summary>
    private async Task<Subscription?> GetActiveSubscriptionForSessionAsync(int clientId, bool isGroupSession)
    {
        var today = DateTime.Today;
        
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .Where(s => s.ClientId == clientId)
            .Where(s => s.IsActive)
            .Where(s => s.EndDate >= today)
            .Where(s => s.RemainingVisits > 0)
            .Where(s => isGroupSession ? s.Plan.AllowGroupTrainings : s.Plan.AllowIndividualTrainings)
            .OrderBy(s => s.EndDate) // Сначала используем те, что скоро истекают
            .FirstOrDefaultAsync();
    }
}

