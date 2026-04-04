using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FitnessSystem.Controllers;

/// <summary>
/// Контроллер для работы с тренировочными занятиями
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class TrainingSessionsController : Controller
{
    private readonly ITrainingSessionService _trainingSessionService;
    private readonly ITrainingTypeService _trainingTypeService;
    private readonly ITrainerService _trainerService;

    public TrainingSessionsController(
        ITrainingSessionService trainingSessionService,
        ITrainingTypeService trainingTypeService,
        ITrainerService trainerService)
    {
        _trainingSessionService = trainingSessionService;
        _trainingTypeService = trainingTypeService;
        _trainerService = trainerService;
    }

    // GET: TrainingSessions
    public async Task<IActionResult> Index(DateTime? date)
    {
        IEnumerable<TrainingSessionDto> sessions;
        
        if (date.HasValue)
        {
            sessions = await _trainingSessionService.GetTrainingSessionsByDateAsync(date.Value);
        }
        else
        {
            sessions = await _trainingSessionService.GetAllTrainingSessionsAsync();
        }

        ViewBag.SelectedDate = date;
        return View(sessions);
    }

    // GET: TrainingSessions/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
        if (trainingSession == null)
        {
            return NotFound();
        }

        return View(trainingSession);
    }

    // GET: TrainingSessions/Create
    public async Task<IActionResult> Create()
    {
        var trainingTypes = await _trainingTypeService.GetAllTrainingTypesAsync();
        var trainers = await _trainerService.GetAllTrainersAsync();
        
        ViewBag.TrainingTypes = new SelectList(trainingTypes, "Id", "Name");
        ViewBag.Trainers = new SelectList(trainers, "Id", "FullName");
        return View();
    }

    // POST: TrainingSessions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainingSessionDto dto)
    {
        if (ModelState.IsValid)
        {
            await _trainingSessionService.CreateTrainingSessionAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        var trainingTypes = await _trainingTypeService.GetAllTrainingTypesAsync();
        var trainers = await _trainerService.GetAllTrainersAsync();
        
        ViewBag.TrainingTypes = new SelectList(trainingTypes, "Id", "Name");
        ViewBag.Trainers = new SelectList(trainers, "Id", "FullName");
        return View(dto);
    }

    // GET: TrainingSessions/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
        if (trainingSession == null)
        {
            return NotFound();
        }

        var dto = new CreateTrainingSessionDto
        {
            TrainingTypeId = trainingSession.TrainingTypeId,
            TrainerId = trainingSession.TrainerId,
            Date = trainingSession.Date,
            Time = trainingSession.Time,
            Duration = trainingSession.Duration,
            IsGroup = trainingSession.IsGroup,
            MaxParticipants = trainingSession.MaxParticipants
        };

        var trainingTypes = await _trainingTypeService.GetAllTrainingTypesAsync();
        var trainers = await _trainerService.GetAllTrainersAsync();
        
        ViewBag.TrainingTypes = new SelectList(trainingTypes, "Id", "Name");
        ViewBag.Trainers = new SelectList(trainers, "Id", "FullName");
        return View(dto);
    }

    // POST: TrainingSessions/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CreateTrainingSessionDto dto)
    {
        if (ModelState.IsValid)
        {
            var result = await _trainingSessionService.UpdateTrainingSessionAsync(id, dto);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }
            return NotFound();
        }

        var trainingTypes = await _trainingTypeService.GetAllTrainingTypesAsync();
        var trainers = await _trainerService.GetAllTrainersAsync();
        
        ViewBag.TrainingTypes = new SelectList(trainingTypes, "Id", "Name");
        ViewBag.Trainers = new SelectList(trainers, "Id", "FullName");
        return View(dto);
    }

    // GET: TrainingSessions/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
        if (trainingSession == null)
        {
            return NotFound();
        }

        return View(trainingSession);
    }

    // POST: TrainingSessions/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _trainingSessionService.DeleteTrainingSessionAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

