using Microsoft.EntityFrameworkCore;
using TicketTracker.Models;
namespace TicketTracker.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Ticket>(e =>
        {
            e.Property(t => t.Title).HasMaxLength(100).IsRequired();
            e.Property(t => t.Description).HasMaxLength(1000).IsRequired();
            e.Property(t => t.CustomerEmail).HasMaxLength(254).IsRequired();
            e.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            // SQLite drops DateTimeKind; re-mark as UTC so JSON carries a "Z".
            e.Property(t => t.CreatedDate).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            e.HasIndex(t => t.Status);
        });
    }
}
