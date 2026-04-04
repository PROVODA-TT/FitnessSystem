using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.App.Controllers;

public class ScheduleController : AppControllerBase
{
    private readonly ITrainingSessionService _trainingSessionService;

    public ScheduleController(ITrainingSessionService trainingSessionService)
    {
        _trainingSessionService = trainingSessionService;
    }

    public async Task<IActionResult> Index(DateTime? date)
    {
        var sessions = date.HasValue
            ? await _trainingSessionService.GetTrainingSessionsByDateAsync(date.Value)
            : await _trainingSessionService.GetAllTrainingSessionsAsync();

        ViewBag.SelectedDate = date;
        return View(sessions);
    }
}

