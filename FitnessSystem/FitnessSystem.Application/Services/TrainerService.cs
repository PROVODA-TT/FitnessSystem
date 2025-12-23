using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Сервис для работы с тренерами
/// </summary>
public class TrainerService : ITrainerService
{
    private readonly FitnessDbContext _context;

    public TrainerService(FitnessDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TrainerDto>> GetAllTrainersAsync()
    {
        return await _context.Trainers
            .Include(t => t.User)
            .Select(t => new TrainerDto
            {
                Id = t.Id,
                UserId = t.UserId,
                FullName = t.User.FullName,
                Email = t.User.Email,
                Specialization = t.Specialization
            })
            .ToListAsync();
    }

    public async Task<TrainerDto?> GetTrainerByIdAsync(int id)
    {
        var trainer = await _context.Trainers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
            return null;

        return new TrainerDto
        {
            Id = trainer.Id,
            UserId = trainer.UserId,
            FullName = trainer.User.FullName,
            Email = trainer.User.Email,
            Specialization = trainer.Specialization
        };
    }

    public async Task<TrainerDto> CreateTrainerAsync(CreateTrainerDto dto)
    {
        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Role = "Trainer"
        };

        var trainer = new Trainer
        {
            User = user,
            Specialization = dto.Specialization
        };

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();

        return new TrainerDto
        {
            Id = trainer.Id,
            UserId = trainer.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Specialization = trainer.Specialization
        };
    }

    public async Task<bool> UpdateTrainerAsync(int id, CreateTrainerDto dto)
    {
        var trainer = await _context.Trainers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
            return false;

        trainer.User.FullName = dto.FullName;
        trainer.User.Email = dto.Email;
        trainer.Specialization = dto.Specialization;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTrainerAsync(int id)
    {
        var trainer = await _context.Trainers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
            return false;

        _context.Users.Remove(trainer.User);
        await _context.SaveChangesAsync();
        return true;
    }
}








