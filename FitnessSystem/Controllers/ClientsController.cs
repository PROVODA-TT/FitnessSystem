using Microsoft.AspNetCore.Mvc;
using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FitnessSystem.Controllers;

/// <summary>
/// Контроллер для работы с клиентами
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class ClientsController : Controller
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    // GET: Clients
    public async Task<IActionResult> Index()
    {
        var clients = await _clientService.GetAllClientsAsync();
        return View(clients);
    }

    // GET: Clients/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var client = await _clientService.GetClientByIdAsync(id.Value);
        if (client == null)
        {
            return NotFound();
        }

        return View(client);
    }

    // GET: Clients/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Clients/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateClientDto dto)
    {
        if (ModelState.IsValid)
        {
            await _clientService.CreateClientAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        return View(dto);
    }

    // GET: Clients/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var client = await _clientService.GetClientByIdAsync(id.Value);
        if (client == null)
        {
            return NotFound();
        }

        var dto = new CreateClientDto
        {
            FullName = client.FullName,
            Email = client.Email,
            Phone = client.Phone
        };

        return View(dto);
    }

    // POST: Clients/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CreateClientDto dto)
    {
        if (ModelState.IsValid)
        {
            var result = await _clientService.UpdateClientAsync(id, dto);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }
            return NotFound();
        }
        return View(dto);
    }

    // GET: Clients/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var client = await _clientService.GetClientByIdAsync(id.Value);
        if (client == null)
        {
            return NotFound();
        }

        return View(client);
    }

    // POST: Clients/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _clientService.DeleteClientAsync(id);
        return RedirectToAction(nameof(Index));
    }
}








