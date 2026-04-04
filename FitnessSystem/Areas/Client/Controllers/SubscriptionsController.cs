using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

public class SubscriptionsController : ClientControllerBase
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IClientService _clientService;

    public SubscriptionsController(
        ISubscriptionService subscriptionService,
        IClientService clientService)
    {
        _subscriptionService = subscriptionService;
        _clientService = clientService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var client = await _clientService.GetClientByUserIdAsync(userId);
        
        if (client == null)
        {
            return NotFound("Клиент не найден");
        }

        var subscriptions = await _subscriptionService.GetClientSubscriptionsAsync(client.Id);
        
        return View(subscriptions);
    }

    public async Task<IActionResult> Buy()
    {
        var plans = await _subscriptionService.GetAllPlansAsync();
        
        // Разделяем на категории для красивого отображения
        var viewModel = new BuySubscriptionViewModel
        {
            GroupPlans = plans.Where(p => p.AllowGroupTrainings && !p.AllowIndividualTrainings).ToList(),
            IndividualPlans = plans.Where(p => p.AllowIndividualTrainings && !p.AllowGroupTrainings).ToList(),
            ComboPlans = plans.Where(p => p.AllowGroupTrainings && p.AllowIndividualTrainings).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Purchase(int planId)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var client = await _clientService.GetClientByUserIdAsync(userId);
        
        if (client == null)
        {
            TempData["Error"] = "Клиент не найден.";
            return RedirectToAction(nameof(Buy));
        }

        var plan = await _subscriptionService.GetPlanByIdAsync(planId);
        if (plan == null)
        {
            TempData["Error"] = "План абонемента не найден.";
            return RedirectToAction(nameof(Buy));
        }

        try
        {
            await _subscriptionService.PurchaseSubscriptionAsync(client.Id, planId);
            TempData["Success"] = $"Абонемент \"{plan.Name}\" успешно приобретён!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Ошибка при покупке: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }
}

public class BuySubscriptionViewModel
{
    public List<SubscriptionPlanDto> GroupPlans { get; set; } = new();
    public List<SubscriptionPlanDto> IndividualPlans { get; set; } = new();
    public List<SubscriptionPlanDto> ComboPlans { get; set; } = new();
}
