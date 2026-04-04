using Microsoft.AspNetCore.Mvc;
using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FitnessSystem.Controllers;

/// <summary>
/// Контроллер для работы с тренерами
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class TrainersController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainersController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    // GET: Trainers
    public async Task<IActionResult> Index()
    {
        var trainers = await _trainerService.GetAllTrainersAsync();
        return View(trainers);
    }

    // GET: Trainers/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainer = await _trainerService.GetTrainerByIdAsync(id.Value);
        if (trainer == null)
        {
            return NotFound();
        }

        return View(trainer);
    }

    // GET: Trainers/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Trainers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerDto dto)
    {
        if (ModelState.IsValid)
        {
            await _trainerService.CreateTrainerAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        return View(dto);
    }

    // GET: Trainers/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainer = await _trainerService.GetTrainerByIdAsync(id.Value);
        if (trainer == null)
        {
            return NotFound();
        }

        var dto = new CreateTrainerDto
        {
            FullName = trainer.FullName,
            Email = trainer.Email,
            Specialization = trainer.Specialization
        };

        return View(dto);
    }

    // POST: Trainers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CreateTrainerDto dto)
    {
        if (ModelState.IsValid)
        {
            var result = await _trainerService.UpdateTrainerAsync(id, dto);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }
            return NotFound();
        }
        return View(dto);
    }

    // GET: Trainers/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var trainer = await _trainerService.GetTrainerByIdAsync(id.Value);
        if (trainer == null)
        {
            return NotFound();
        }

        return View(trainer);
    }

    // POST: Trainers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _trainerService.DeleteTrainerAsync(id);
        return RedirectToAction(nameof(Index));
    }
}








