using System.ComponentModel.DataAnnotations;
namespace TicketTracker.Models;

public class TicketCreateViewModel
{
    [Required, StringLength(100), Display(Name = "Title")]
    public string Title { get; set; } = "";

    [Required, StringLength(1000), Display(Name = "Description")]
    public string Description { get; set; } = "";

    [Required, EmailAddress, StringLength(254), Display(Name = "Customer email")]
    public string CustomerEmail { get; set; } = "";

    [Display(Name = "Priority")]
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
}

public class TicketDetailsViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public string CustomerEmail { get; init; } = "";
    public TicketPriority Priority { get; init; }
    public TicketStatus Status { get; init; }
    public DateTime CreatedDate { get; init; }

    public static TicketDetailsViewModel From(TicketDto t) => new()
    {
        Id = t.Id, Title = t.Title, Description = t.Description, CustomerEmail = t.CustomerEmail,
        Priority = t.Priority, Status = t.Status, CreatedDate = t.CreatedDate
    };
}
