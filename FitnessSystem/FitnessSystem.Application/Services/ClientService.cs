using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Сервис для работы с клиентами
/// </summary>
public class ClientService : IClientService
{
    private readonly FitnessDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ClientService(FitnessDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IEnumerable<ClientDto>> GetAllClientsAsync()
    {
        return await _context.Clients
            .Include(c => c.User)
            .Select(c => new ClientDto
            {
                Id = c.Id,
                UserId = c.UserId,
                FullName = c.User.FullName,
                Email = c.User.Email ?? string.Empty,
                Phone = c.Phone
            })
            .ToListAsync();
    }

    public async Task<ClientDto?> GetClientByIdAsync(int id)
    {
        var client = await _context.Clients
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
            return null;

        return new ClientDto
        {
            Id = client.Id,
            UserId = client.UserId,
            FullName = client.User.FullName,
            Email = client.User.Email ?? string.Empty,
            Phone = client.Phone
        };
    }

    public async Task<ClientDto?> GetClientByUserIdAsync(int userId)
    {
        var client = await _context.Clients
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (client == null)
            return null;

        return new ClientDto
        {
            Id = client.Id,
            UserId = client.UserId,
            FullName = client.User.FullName,
            Email = client.User.Email ?? string.Empty,
            Phone = client.Phone
        };
    }

    public async Task<ClientDto> CreateClientAsync(CreateClientDto dto)
    {
        var user = new ApplicationUser
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = string.IsNullOrWhiteSpace(dto.Email) ? dto.Phone : dto.Email,
            PhoneNumber = dto.Phone
        };

        var client = new Client
        {
            User = user,
            Phone = dto.Phone
        };

        var password = string.IsNullOrWhiteSpace(dto.Password) ? "ChangeMe123!" : dto.Password;

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            var details = string.Join("; ", createResult.Errors.Select(e => $"{e.Code}: {e.Description}"));
            throw new InvalidOperationException($"Failed to create user. {details}");
        }

        await _userManager.AddToRoleAsync(user, Roles.Client);

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return new ClientDto
        {
            Id = client.Id,
            UserId = client.UserId,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Phone = client.Phone
        };
    }

    public async Task<bool> UpdateClientAsync(int id, CreateClientDto dto)
    {
        var client = await _context.Clients
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
            return false;

        client.User.FullName = dto.FullName;
        client.User.Email = dto.Email;
        client.User.UserName = string.IsNullOrWhiteSpace(dto.Email) ? dto.Phone : dto.Email;
        client.User.PhoneNumber = dto.Phone;
        client.Phone = dto.Phone;

        var updateResult = await _userManager.UpdateAsync(client.User);
        if (!updateResult.Succeeded)
            return false;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteClientAsync(int id)
    {
        var client = await _context.Clients
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
            return false;

        var deleteResult = await _userManager.DeleteAsync(client.User);
        return deleteResult.Succeeded;
    }
}








