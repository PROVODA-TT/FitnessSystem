using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

public class ScheduleController : ClientControllerBase
{
    private readonly ITrainingSessionService _trainingSessionService;
    private readonly IEnrollmentService _enrollmentService;
    private readonly IClientService _clientService;

    public ScheduleController(
        ITrainingSessionService trainingSessionService,
        IEnrollmentService enrollmentService,
        IClientService clientService)
    {
        _trainingSessionService = trainingSessionService;
        _enrollmentService = enrollmentService;
        _clientService = clientService;
    }

    public async Task<IActionResult> Index()
    {
        var sessions = await _trainingSessionService.GetAllTrainingSessionsAsync();
        
        // Фильтруем только будущие тренировки
        var upcomingSessions = sessions
            .Where(s => s.Date >= DateTime.Today)
            .OrderBy(s => s.Date)
            .ThenBy(s => s.Time)
            .ToList();

        return View(upcomingSessions);
    }

    [HttpPost]
    public async Task<IActionResult> Enroll(int id)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var client = await _clientService.GetClientByUserIdAsync(userId);
        
        if (client == null)
        {
            TempData["Error"] = "Клиент не найден.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _enrollmentService.EnrollClientAsync(client.Id, id);
            TempData["Success"] = "Вы успешно записаны на тренировку!";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var client = await _clientService.GetClientByUserIdAsync(userId);
        
        if (client == null)
        {
            TempData["Error"] = "Клиент не найден.";
            return RedirectToAction("Index", "MyEnrollments");
        }

        try
        {
            await _enrollmentService.CancelEnrollmentByClientAndSessionAsync(client.Id, id);
            TempData["Success"] = "Запись отменена.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index", "MyEnrollments");
    }
}
