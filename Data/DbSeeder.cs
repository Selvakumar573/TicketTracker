using TicketTracker.Models;
namespace TicketTracker.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Tickets.Any()) return;
        var now = DateTime.UtcNow;
        Ticket T(string title, string desc, string email, TicketPriority p, TicketStatus s, int daysAgo) => new()
        { Title = title, Description = desc, CustomerEmail = email, Priority = p, Status = s, CreatedDate = now.AddDays(-daysAgo) };

        db.Tickets.AddRange(
            T("Cannot log in to portal", "Password reset email never arrives.", "asha@example.com", TicketPriority.High, TicketStatus.Open, 1),
            T("Invoice shows wrong amount", "March invoice total does not match the order.", "ravi@example.com", TicketPriority.Medium, TicketStatus.InProgress, 2),
            T("Request for dark mode", "Would like a dark theme for night use.", "meena@example.com", TicketPriority.Low, TicketStatus.Open, 3),
            T("App crashes on export", "Exporting a report to PDF closes the app.", "kumar@example.com", TicketPriority.High, TicketStatus.InProgress, 4),
            T("Update billing address", "Need to change the registered billing address.", "divya@example.com", TicketPriority.Low, TicketStatus.Closed, 6),
            T("Slow dashboard loading", "Dashboard takes over 20 seconds to load.", "arun@example.com", TicketPriority.Medium, TicketStatus.Open, 7),
            T("Duplicate notifications", "Receiving each email notification twice.", "lakshmi@example.com", TicketPriority.Low, TicketStatus.Closed, 9),
            T("Two-factor setup help", "QR code for authenticator is not displaying.", "vijay@example.com", TicketPriority.Medium, TicketStatus.Open, 10),
            T("Data missing after migration", "Orders from 2023 are missing after the upgrade.", "sneha@example.com", TicketPriority.High, TicketStatus.InProgress, 12),
            T("Typo on pricing page", "'Enterprice' is misspelled in the header.", "gokul@example.com", TicketPriority.Low, TicketStatus.Closed, 14));
        db.SaveChanges();
    }
}
