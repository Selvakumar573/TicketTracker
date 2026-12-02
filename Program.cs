using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TicketTracker.Data;
using TicketTracker.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=tickets.db"));
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddServerSideBlazor(); // for the optional status-count component

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // no manual DB setup
    DbSeeder.Seed(db);
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Tickets}/{action=Index}/{id?}");
app.MapBlazorHub();
app.Run();
