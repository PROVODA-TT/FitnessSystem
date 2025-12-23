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
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}"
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
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}"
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
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}"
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
            TrainingSessionInfo = $"{enrollment.TrainingSession.TrainingType.Name} - {enrollment.TrainingSession.Date:dd.MM.yyyy} {enrollment.TrainingSession.Time:hh\\:mm}"
        };
    }

    public async Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto dto)
    {
        // Проверка существования клиента и тренировки
        var client = await _context.Clients.FindAsync(dto.ClientId);
        if (client == null)
            throw new ArgumentException("Client not found", nameof(dto.ClientId));

        var trainingSession = await _context.TrainingSessions
            .Include(ts => ts.Enrollments)
            .FirstOrDefaultAsync(ts => ts.Id == dto.TrainingSessionId);

        if (trainingSession == null)
            throw new ArgumentException("Training session not found", nameof(dto.TrainingSessionId));

        // Проверка на дублирование записи
        var existingEnrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.ClientId == dto.ClientId && e.TrainingSessionId == dto.TrainingSessionId);

        if (existingEnrollment != null)
            throw new InvalidOperationException("Client is already enrolled in this training session");

        // Проверка ограничения по количеству участников
        if (trainingSession.IsGroup && trainingSession.Enrollments.Count >= trainingSession.MaxParticipants)
            throw new InvalidOperationException("Training session is full");

        var enrollment = new Enrollment
        {
            ClientId = dto.ClientId,
            TrainingSessionId = dto.TrainingSessionId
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
}








