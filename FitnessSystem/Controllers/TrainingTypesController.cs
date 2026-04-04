using Microsoft.AspNetCore.Mvc;
using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FitnessSystem.Controllers;

/// <summary>
/// Контроллер для работы с типами тренировок
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class TrainingTypesController : Controller
{
    private readonly ITrainingTypeService _trainingTypeService;

    public TrainingTypesController(ITrainingTypeService trainingTypeService)
    {
        _trainingTypeService = trainingTypeService;
    }

    // GET: TrainingTypes
    public async Task<IActionResult> Index()
    {
        var trainingTypes = await _trainingTypeService.GetAllTrainingTypesAsync();
        return View(trainingTypes);
    }

    // GET: TrainingTypes/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainingType = await _trainingTypeService.GetTrainingTypeByIdAsync(id.Value);
        if (trainingType == null)
        {
            return NotFound();
        }

        return View(trainingType);
    }

    // GET: TrainingTypes/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TrainingTypes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainingTypeDto dto)
    {
        if (ModelState.IsValid)
        {
            await _trainingTypeService.CreateTrainingTypeAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        return View(dto);
    }

    // GET: TrainingTypes/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainingType = await _trainingTypeService.GetTrainingTypeByIdAsync(id.Value);
        if (trainingType == null)
        {
            return NotFound();
        }

        var dto = new CreateTrainingTypeDto
        {
            Name = trainingType.Name,
            Description = trainingType.Description
        };

        return View(dto);
    }

    // POST: TrainingTypes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CreateTrainingTypeDto dto)
    {
        if (ModelState.IsValid)
        {
            var result = await _trainingTypeService.UpdateTrainingTypeAsync(id, dto);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }
            return NotFound();
        }
        return View(dto);
    }

    // GET: TrainingTypes/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainingType = await _trainingTypeService.GetTrainingTypeByIdAsync(id.Value);
        if (trainingType == null)
        {
            return NotFound();
        }

        return View(trainingType);
    }

    // POST: TrainingTypes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _trainingTypeService.DeleteTrainingTypeAsync(id);
        return RedirectToAction(nameof(Index));
    }
}








