using System.Security.Claims;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using FitnessSystem.Models.App;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Areas.App.Controllers;

public class ProfileController : AppControllerBase
{
    private readonly FitnessDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEnrollmentService _enrollmentService;

    public ProfileController(FitnessDbContext db, UserManager<ApplicationUser> userManager, IEnrollmentService enrollmentService)
    {
        _db = db;
        _userManager = userManager;
        _enrollmentService = enrollmentService;
    }

    public async Task<IActionResult> Index()
    {
        var user = await GetCurrentUserAsync();
        var client = await EnsureClientProfileAsync(user.Id, user.PhoneNumber);

        var enrollments = await _enrollmentService.GetEnrollmentsByClientIdAsync(client.Id);

        var vm = new ProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Phone = client.Phone,
            Enrollments = enrollments
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(ProfileViewModel vm)
    {
        var user = await GetCurrentUserAsync();
        var client = await EnsureClientProfileAsync(user.Id, user.PhoneNumber);

        user.FullName = vm.FullName;
        user.Email = vm.Email;
        user.UserName = string.IsNullOrWhiteSpace(vm.Email) ? vm.Phone : vm.Email;
        user.PhoneNumber = vm.Phone;

        client.Phone = vm.Phone;

        var update = await _userManager.UpdateAsync(user);
        if (!update.Succeeded)
        {
            foreach (var err in update.Errors)
                ModelState.AddModelError("", err.Description);

            vm.Enrollments = await _enrollmentService.GetEnrollmentsByClientIdAsync(client.Id);
            return View("Index", vm);
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<ApplicationUser> GetCurrentUserAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            throw new InvalidOperationException("Invalid user id claim.");

        return await _userManager.Users.FirstAsync(u => u.Id == userId);
    }

    private async Task<FitnessSystem.Infrastructure.Entities.Client> EnsureClientProfileAsync(int userId, string? fallbackPhone)
    {
        var client = await _db.Clients.FirstOrDefaultAsync(c => c.UserId == userId);
        if (client != null)
            return client;

        client = new FitnessSystem.Infrastructure.Entities.Client
        {
            UserId = userId,
            Phone = fallbackPhone ?? string.Empty
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return client;
    }
}

