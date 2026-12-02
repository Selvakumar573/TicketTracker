using System.ComponentModel.DataAnnotations;
namespace TicketTracker.Models;

// Enums start at 1 so a missing/zero value fails [EnumDataType] validation.
public enum TicketPriority { Low = 1, Medium = 2, High = 3 }
public enum TicketStatus { Open = 1, InProgress = 2, Closed = 3 }

/// <summary>Database entity. Never bound directly to views or API payloads.</summary>
public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}

public record TicketDto(int Id, string Title, string Description, string CustomerEmail,
    TicketPriority Priority, TicketStatus Status, DateTime CreatedDate);

public class CreateTicketRequest
{
    [Required, StringLength(100)] public string Title { get; set; } = "";
    [Required, StringLength(1000)] public string Description { get; set; } = "";
    [Required, EmailAddress, StringLength(254)] public string CustomerEmail { get; set; } = "";
    [EnumDataType(typeof(TicketPriority))] public TicketPriority Priority { get; set; }
}

public class UpdateStatusRequest
{
    [EnumDataType(typeof(TicketStatus))] public TicketStatus Status { get; set; }
}

public enum StatusChangeOutcome { Success, NotFound, AlreadyClosed }
public record StatusChangeResult(StatusChangeOutcome Outcome, TicketDto? Ticket = null);
