using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Сервис для работы с тренерами
/// </summary>
public class TrainerService : ITrainerService
{
    private readonly FitnessDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TrainerService(FitnessDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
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
                Email = t.User.Email ?? string.Empty,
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
            Email = trainer.User.Email ?? string.Empty,
            Specialization = trainer.Specialization
        };
    }

    public async Task<TrainerDto> CreateTrainerAsync(CreateTrainerDto dto)
    {
        var user = new ApplicationUser
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email
        };

        var trainer = new Trainer
        {
            User = user,
            Specialization = dto.Specialization
        };

        var password = string.IsNullOrWhiteSpace(dto.Password) ? "ChangeMe123!" : dto.Password;

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            var details = string.Join("; ", createResult.Errors.Select(e => $"{e.Code}: {e.Description}"));
            throw new InvalidOperationException($"Failed to create user. {details}");
        }

        await _userManager.AddToRoleAsync(user, Roles.Trainer);

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();

        return new TrainerDto
        {
            Id = trainer.Id,
            UserId = trainer.UserId,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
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
        trainer.User.UserName = dto.Email;
        trainer.Specialization = dto.Specialization;

        var updateResult = await _userManager.UpdateAsync(trainer.User);
        if (!updateResult.Succeeded)
            return false;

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

        var deleteResult = await _userManager.DeleteAsync(trainer.User);
        return deleteResult.Succeeded;
    }
}








