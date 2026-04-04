using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessSystem.Areas.Admin.Controllers;

/// <summary>
/// Контроллер для работы с тренировочными занятиями (админка)
/// </summary>
public class TrainingSessionsController : AdminControllerBase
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

 public async Task<IActionResult> Index(DateTime? date)
 {
 IEnumerable<TrainingSessionDto> sessions;

 if (date.HasValue)
 sessions = await _trainingSessionService.GetTrainingSessionsByDateAsync(date.Value);
 else
 sessions = await _trainingSessionService.GetAllTrainingSessionsAsync();

 ViewBag.SelectedDate = date;
 return View(sessions);
 }


 public async Task<IActionResult> Details(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
 if (trainingSession == null)
 return NotFound();

 return View(trainingSession);
 }


 public async Task<IActionResult> Create()
 {
 await PopulateSelectsAsync();
 return View();
 }


 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(CreateTrainingSessionDto dto)
 {
 if (!ModelState.IsValid)
 {
 await PopulateSelectsAsync();
 return View(dto);
 }

 await _trainingSessionService.CreateTrainingSessionAsync(dto);
 return RedirectToAction(nameof(Index));
 }


 public async Task<IActionResult> Edit(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
 if (trainingSession == null)
 return NotFound();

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

 await PopulateSelectsAsync();
 return View(dto);
 }


 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(int id, CreateTrainingSessionDto dto)
 {
 if (!ModelState.IsValid)
 {
 await PopulateSelectsAsync();
 return View(dto);
 }

 var result = await _trainingSessionService.UpdateTrainingSessionAsync(id, dto);
 if (!result)
 return NotFound();

 return RedirectToAction(nameof(Index));
 }


 public async Task<IActionResult> Delete(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
 if (trainingSession == null)
 return NotFound();

 return View(trainingSession);
 }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _trainingSessionService.DeleteTrainingSessionAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelectsAsync()
    {
        var trainingTypes = await _trainingTypeService.GetAllTrainingTypesAsync();
        var trainers = await _trainerService.GetAllTrainersAsync();

        ViewBag.TrainingTypes = new SelectList(trainingTypes, "Id", "Name");
        ViewBag.Trainers = new SelectList(trainers, "Id", "FullName");
    }
}

