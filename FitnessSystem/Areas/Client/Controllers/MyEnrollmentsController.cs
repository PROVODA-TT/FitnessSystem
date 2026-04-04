using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

public class MyEnrollmentsController : ClientControllerBase
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly IClientService _clientService;

    public MyEnrollmentsController(
        IEnrollmentService enrollmentService,
        IClientService clientService)
    {
        _enrollmentService = enrollmentService;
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

        var enrollments = await _enrollmentService.GetEnrollmentsByClientIdAsync(client.Id);
        
        // Сортируем по дате
        var sortedEnrollments = enrollments
            .OrderByDescending(e => e.TrainingSessionDate)
            .ToList();

        return View(sortedEnrollments);
    }
}
