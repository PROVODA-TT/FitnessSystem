using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly FitnessDbContext _context;

    public SubscriptionService(FitnessDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SubscriptionPlanDto>> GetAllPlansAsync()
    {
        return await _context.SubscriptionPlans
            .AsNoTracking()
            .OrderBy(p => p.Price)
            .Select(p => new SubscriptionPlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                IncludedVisits = p.IncludedVisits,
                DurationDays = p.DurationDays,
                AllowGroupTrainings = p.AllowGroupTrainings,
                AllowIndividualTrainings = p.AllowIndividualTrainings,
                Price = p.Price
            })
            .ToListAsync();
    }

    public async Task<SubscriptionPlanDto?> GetPlanByIdAsync(int id)
    {
        return await _context.SubscriptionPlans
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new SubscriptionPlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                IncludedVisits = p.IncludedVisits,
                DurationDays = p.DurationDays,
                AllowGroupTrainings = p.AllowGroupTrainings,
                AllowIndividualTrainings = p.AllowIndividualTrainings,
                Price = p.Price
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<SubscriptionDto>> GetClientSubscriptionsAsync(int clientId)
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .Include(s => s.Client)
            .ThenInclude(c => c.User)
            .Where(s => s.ClientId == clientId)
            .OrderByDescending(s => s.StartDate)
            .Select(s => new SubscriptionDto
            {
                Id = s.Id,
                ClientId = s.ClientId,
                ClientName = s.Client.User.FullName,
                SubscriptionPlanId = s.SubscriptionPlanId,
                PlanName = s.Plan.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                RemainingVisits = s.RemainingVisits,
                IsActive = s.IsActive
            })
            .ToListAsync();
    }

    public async Task<SubscriptionDto> PurchaseSubscriptionAsync(int clientId, int planId)
    {
        var client = await _context.Clients
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == clientId);

        if (client == null)
            throw new ArgumentException("Клиент не найден");

        var plan = await _context.SubscriptionPlans.FindAsync(planId);
        if (plan == null)
            throw new ArgumentException("План абонемента не найден");

        var today = DateTime.Today;
        var subscription = new Subscription
        {
            ClientId = clientId,
            SubscriptionPlanId = planId,
            StartDate = today,
            EndDate = today.AddDays(plan.DurationDays),
            RemainingVisits = plan.IncludedVisits,
            IsActive = true
        };

        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        return new SubscriptionDto
        {
            Id = subscription.Id,
            ClientId = subscription.ClientId,
            ClientName = client.User.FullName,
            SubscriptionPlanId = subscription.SubscriptionPlanId,
            PlanName = plan.Name,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            RemainingVisits = subscription.RemainingVisits,
            IsActive = subscription.IsActive
        };
    }
}

