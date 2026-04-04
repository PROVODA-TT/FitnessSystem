using System.Security.Claims;
using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Areas.App.Controllers;

public class BookingsController : AppControllerBase
{
    private readonly FitnessDbContext _db;
    private readonly IEnrollmentService _enrollmentService;

    public BookingsController(FitnessDbContext db, IEnrollmentService enrollmentService)
    {
        _db = db;
        _enrollmentService = enrollmentService;
    }

    public async Task<IActionResult> Index()
    {
        var client = await GetCurrentClientAsync();
        var enrollments = await _enrollmentService.GetEnrollmentsByClientIdAsync(client.Id);
        return View(enrollments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int trainingSessionId)
    {
        var client = await GetCurrentClientAsync();

        try
        {
            await _enrollmentService.CreateEnrollmentAsync(new CreateEnrollmentDto
            {
                ClientId = client.Id,
                TrainingSessionId = trainingSessionId
            });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _enrollmentService.CancelEnrollmentAsync(id);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<Infrastructure.Entities.Client> GetCurrentClientAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            throw new InvalidOperationException("Invalid user id claim.");

        var client = await _db.Clients.FirstOrDefaultAsync(c => c.UserId == userId);
        if (client == null)
            throw new InvalidOperationException("Client profile not found.");

        return client;
    }
}

