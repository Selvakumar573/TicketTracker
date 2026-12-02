using Microsoft.EntityFrameworkCore;
using TicketTracker.Data;
using TicketTracker.Models;
namespace TicketTracker.Services;

public interface ITicketService
{
    Task<IReadOnlyList<TicketDto>> GetAllAsync(TicketStatus? status, string? search, CancellationToken ct = default);
    Task<TicketDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TicketDto> CreateAsync(CreateTicketRequest request, CancellationToken ct = default);
    Task<StatusChangeResult> UpdateStatusAsync(int id, TicketStatus newStatus, CancellationToken ct = default);
    Task<IReadOnlyDictionary<TicketStatus, int>> GetStatusCountsAsync(CancellationToken ct = default);
}

public class TicketService(AppDbContext db) : ITicketService
{
    public async Task<IReadOnlyList<TicketDto>> GetAllAsync(TicketStatus? status, string? search, CancellationToken ct = default)
    {
        var query = db.Tickets.AsNoTracking();
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(t => EF.Functions.Like(t.Title, pattern)); // case-insensitive in SQLite
        }
        var items = await query.OrderByDescending(t => t.CreatedDate).ThenByDescending(t => t.Id).ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<TicketDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var t = await db.Tickets.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return t is null ? null : ToDto(t);
    }

    public async Task<TicketDto> CreateAsync(CreateTicketRequest r, CancellationToken ct = default)
    {
        var ticket = new Ticket
        {
            Title = r.Title.Trim(),
            Description = r.Description.Trim(),
            CustomerEmail = r.CustomerEmail.Trim(),
            Priority = r.Priority,
            Status = TicketStatus.Open,          // new tickets always start Open
            CreatedDate = DateTime.UtcNow
        };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(ct);
        return ToDto(ticket);
    }

    public async Task<StatusChangeResult> UpdateStatusAsync(int id, TicketStatus newStatus, CancellationToken ct = default)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (ticket is null) return new(StatusChangeOutcome.NotFound);
        if (ticket.Status == TicketStatus.Closed) return new(StatusChangeOutcome.AlreadyClosed); // Closed is final

        ticket.Status = newStatus;
        await db.SaveChangesAsync(ct);
        return new(StatusChangeOutcome.Success, ToDto(ticket));
    }

    public async Task<IReadOnlyDictionary<TicketStatus, int>> GetStatusCountsAsync(CancellationToken ct = default)
    {
        var grouped = await db.Tickets.AsNoTracking().GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() }).ToListAsync(ct);
        return Enum.GetValues<TicketStatus>().ToDictionary(s => s, s => grouped.FirstOrDefault(g => g.Status == s)?.Count ?? 0);
    }

    private static TicketDto ToDto(Ticket t) =>
        new(t.Id, t.Title, t.Description, t.CustomerEmail, t.Priority, t.Status, t.CreatedDate);
}
