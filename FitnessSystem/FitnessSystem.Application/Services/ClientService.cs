using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Сервис для работы с клиентами
/// </summary>
public class ClientService : IClientService
{
    private readonly FitnessDbContext _context;

    public ClientService(FitnessDbContext context)
    {
        _context = context;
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
                Email = c.User.Email,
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
            Email = client.User.Email,
            Phone = client.Phone
        };
    }

    public async Task<ClientDto> CreateClientAsync(CreateClientDto dto)
    {
        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Role = "Client"
        };

        var client = new Client
        {
            User = user,
            Phone = dto.Phone
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return new ClientDto
        {
            Id = client.Id,
            UserId = client.UserId,
            FullName = user.FullName,
            Email = user.Email,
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
        client.Phone = dto.Phone;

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

        _context.Users.Remove(client.User);
        await _context.SaveChangesAsync();
        return true;
    }
}








