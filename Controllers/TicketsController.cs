using Microsoft.AspNetCore.Mvc;
using TicketTracker.Models;
using TicketTracker.Services;
namespace TicketTracker.Controllers;

public class TicketsController(ITicketService tickets) : Controller
{
    // The list is rendered client-side from the API (search/filter without reload).
    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Create() => View(new TicketCreateViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketCreateViewModel vm, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(vm);
        var created = await tickets.CreateAsync(new CreateTicketRequest
        {
            Title = vm.Title, Description = vm.Description, CustomerEmail = vm.CustomerEmail, Priority = vm.Priority
        }, ct);
        TempData["Success"] = $"Ticket #{created.Id} \"{created.Title}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
        => await tickets.GetByIdAsync(id, ct) is { } t ? View(TicketDetailsViewModel.From(t)) : NotFound();
}
