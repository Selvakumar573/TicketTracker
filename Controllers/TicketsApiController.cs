using Microsoft.AspNetCore.Mvc;
using TicketTracker.Models;
using TicketTracker.Services;
namespace TicketTracker.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsApiController(ITicketService tickets) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketDto>>> List([FromQuery] TicketStatus? status, [FromQuery] string? search, CancellationToken ct)
        => Ok(await tickets.GetAllAsync(status, search, ct));

    [HttpGet("{id:int}", Name = "GetTicketById")]
    public async Task<ActionResult<TicketDto>> Get(int id, CancellationToken ct)
        => await tickets.GetByIdAsync(id, ct) is { } t ? Ok(t) : NotFound();

    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create([FromBody] CreateTicketRequest request, CancellationToken ct)
    {
        // [ApiController] already returns 400 + validation errors when ModelState is invalid.
        var created = await tickets.CreateAsync(request, ct);
        return CreatedAtRoute("GetTicketById", new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TicketDto>> UpdateStatus(int id, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    {
        var result = await tickets.UpdateStatusAsync(id, request.Status, ct);
        return result.Outcome switch
        {
            StatusChangeOutcome.NotFound => NotFound(),
            StatusChangeOutcome.AlreadyClosed => Conflict(new ProblemDetails
            { Status = 409, Title = "Ticket is already closed", Detail = "A closed ticket cannot change status." }),
            _ => Ok(result.Ticket)
        };
    }
}
