using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FitnessSystem.Controllers;

/// <summary>
/// Контроллер для работы с записями на тренировки
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class EnrollmentsController : Controller
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly IClientService _clientService;
    private readonly ITrainingSessionService _trainingSessionService;

    public EnrollmentsController(
        IEnrollmentService enrollmentService,
        IClientService clientService,
        ITrainingSessionService trainingSessionService)
    {
        _enrollmentService = enrollmentService;
        _clientService = clientService;
        _trainingSessionService = trainingSessionService;
    }

    // GET: Enrollments
    public async Task<IActionResult> Index()
    {
        var enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
        return View(enrollments);
    }

    // GET: Enrollments/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id.Value);
        if (enrollment == null)
        {
            return NotFound();
        }

        return View(enrollment);
    }

    // GET: Enrollments/Create
    public async Task<IActionResult> Create(int? trainingSessionId)
    {
        var clients = await _clientService.GetAllClientsAsync();
        var trainingSessions = await _trainingSessionService.GetAllTrainingSessionsAsync();
        
        ViewBag.Clients = new SelectList(clients, "Id", "FullName");
        ViewBag.TrainingSessions = new SelectList(
            trainingSessions.Select(ts => new { 
                Id = ts.Id, 
                Name = $"{ts.TrainingTypeName} - {ts.Date:dd.MM.yyyy} {ts.Time:hh\\:mm}" 
            }), 
            "Id", 
            "Name"
        );
        ViewBag.SelectedTrainingSessionId = trainingSessionId;
        return View();
    }

    // POST: Enrollments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateEnrollmentDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _enrollmentService.CreateEnrollmentAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        var clients = await _clientService.GetAllClientsAsync();
        var trainingSessions = await _trainingSessionService.GetAllTrainingSessionsAsync();
        
        ViewBag.Clients = new SelectList(clients, "Id", "FullName");
        ViewBag.TrainingSessions = new SelectList(
            trainingSessions.Select(ts => new { 
                Id = ts.Id, 
                Name = $"{ts.TrainingTypeName} - {ts.Date:dd.MM.yyyy} {ts.Time:hh\\:mm}" 
            }), 
            "Id", 
            "Name"
        );
        return View(dto);
    }

    // GET: Enrollments/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id.Value);
        if (enrollment == null)
        {
            return NotFound();
        }

        return View(enrollment);
    }

    // POST: Enrollments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _enrollmentService.DeleteEnrollmentAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

