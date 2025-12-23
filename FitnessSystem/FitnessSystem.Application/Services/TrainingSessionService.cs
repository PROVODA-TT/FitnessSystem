using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Сервис для работы с тренировочными занятиями
/// </summary>
public class TrainingSessionService : ITrainingSessionService
{
    private readonly FitnessDbContext _context;

    public TrainingSessionService(FitnessDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetAllTrainingSessionsAsync()
    {
        return await _context.TrainingSessions
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Include(ts => ts.Enrollments)
            .Select(ts => new TrainingSessionDto
            {
                Id = ts.Id,
                TrainingTypeId = ts.TrainingTypeId,
                TrainingTypeName = ts.TrainingType.Name,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName,
                Date = ts.Date,
                Time = ts.Time,
                Duration = ts.Duration,
                IsGroup = ts.IsGroup,
                MaxParticipants = ts.MaxParticipants,
                CurrentParticipants = ts.Enrollments.Count
            })
            .OrderBy(ts => ts.Date)
            .ThenBy(ts => ts.Time)
            .ToListAsync();
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetTrainingSessionsByDateAsync(DateTime date)
    {
        return await _context.TrainingSessions
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Include(ts => ts.Enrollments)
            .Where(ts => ts.Date.Date == date.Date)
            .Select(ts => new TrainingSessionDto
            {
                Id = ts.Id,
                TrainingTypeId = ts.TrainingTypeId,
                TrainingTypeName = ts.TrainingType.Name,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName,
                Date = ts.Date,
                Time = ts.Time,
                Duration = ts.Duration,
                IsGroup = ts.IsGroup,
                MaxParticipants = ts.MaxParticipants,
                CurrentParticipants = ts.Enrollments.Count
            })
            .OrderBy(ts => ts.Time)
            .ToListAsync();
    }

    public async Task<TrainingSessionDto?> GetTrainingSessionByIdAsync(int id)
    {
        var trainingSession = await _context.TrainingSessions
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Include(ts => ts.Enrollments)
            .FirstOrDefaultAsync(ts => ts.Id == id);

        if (trainingSession == null)
            return null;

        return new TrainingSessionDto
        {
            Id = trainingSession.Id,
            TrainingTypeId = trainingSession.TrainingTypeId,
            TrainingTypeName = trainingSession.TrainingType.Name,
            TrainerId = trainingSession.TrainerId,
            TrainerName = trainingSession.Trainer.User.FullName,
            Date = trainingSession.Date,
            Time = trainingSession.Time,
            Duration = trainingSession.Duration,
            IsGroup = trainingSession.IsGroup,
            MaxParticipants = trainingSession.MaxParticipants,
            CurrentParticipants = trainingSession.Enrollments.Count
        };
    }

    public async Task<TrainingSessionDto> CreateTrainingSessionAsync(CreateTrainingSessionDto dto)
    {
        var trainingSession = new TrainingSession
        {
            TrainingTypeId = dto.TrainingTypeId,
            TrainerId = dto.TrainerId,
            Date = dto.Date,
            Time = dto.Time,
            Duration = dto.Duration,
            IsGroup = dto.IsGroup,
            MaxParticipants = dto.MaxParticipants
        };

        _context.TrainingSessions.Add(trainingSession);
        await _context.SaveChangesAsync();

        return await GetTrainingSessionByIdAsync(trainingSession.Id) ?? throw new Exception("Failed to create training session");
    }

    public async Task<bool> UpdateTrainingSessionAsync(int id, CreateTrainingSessionDto dto)
    {
        var trainingSession = await _context.TrainingSessions.FindAsync(id);

        if (trainingSession == null)
            return false;

        trainingSession.TrainingTypeId = dto.TrainingTypeId;
        trainingSession.TrainerId = dto.TrainerId;
        trainingSession.Date = dto.Date;
        trainingSession.Time = dto.Time;
        trainingSession.Duration = dto.Duration;
        trainingSession.IsGroup = dto.IsGroup;
        trainingSession.MaxParticipants = dto.MaxParticipants;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTrainingSessionAsync(int id)
    {
        var trainingSession = await _context.TrainingSessions.FindAsync(id);

        if (trainingSession == null)
            return false;

        _context.TrainingSessions.Remove(trainingSession);
        await _context.SaveChangesAsync();
        return true;
    }
}








