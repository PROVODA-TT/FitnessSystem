using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Сервис для работы с типами тренировок
/// </summary>
public class TrainingTypeService : ITrainingTypeService
{
    private readonly FitnessDbContext _context;

    public TrainingTypeService(FitnessDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TrainingTypeDto>> GetAllTrainingTypesAsync()
    {
        return await _context.TrainingTypes
            .Select(tt => new TrainingTypeDto
            {
                Id = tt.Id,
                Name = tt.Name,
                Description = tt.Description
            })
            .ToListAsync();
    }

    public async Task<TrainingTypeDto?> GetTrainingTypeByIdAsync(int id)
    {
        var trainingType = await _context.TrainingTypes.FindAsync(id);

        if (trainingType == null)
            return null;

        return new TrainingTypeDto
        {
            Id = trainingType.Id,
            Name = trainingType.Name,
            Description = trainingType.Description
        };
    }

    public async Task<TrainingTypeDto> CreateTrainingTypeAsync(CreateTrainingTypeDto dto)
    {
        var trainingType = new TrainingType
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.TrainingTypes.Add(trainingType);
        await _context.SaveChangesAsync();

        return new TrainingTypeDto
        {
            Id = trainingType.Id,
            Name = trainingType.Name,
            Description = trainingType.Description
        };
    }

    public async Task<bool> UpdateTrainingTypeAsync(int id, CreateTrainingTypeDto dto)
    {
        var trainingType = await _context.TrainingTypes.FindAsync(id);

        if (trainingType == null)
            return false;

        trainingType.Name = dto.Name;
        trainingType.Description = dto.Description;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTrainingTypeAsync(int id)
    {
        var trainingType = await _context.TrainingTypes.FindAsync(id);

        if (trainingType == null)
            return false;

        _context.TrainingTypes.Remove(trainingType);
        await _context.SaveChangesAsync();
        return true;
    }
}








