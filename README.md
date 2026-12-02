# Support Ticket Tracker (ASP.NET Core MVC + Web API, .NET 9)

A small support ticket tracker with MVC pages, a REST API, a JavaScript list page and a Blazor status-count component.

## Run
```
dotnet run
```
Open the URL printed in the console (or run `dotnet run --urls http://localhost:5080` and open that address).
In Visual Studio, set `TicketTracker` as the startup project and press Ctrl+F5.

- Requires the **.NET 9 SDK** (the assignment mentions .NET 10; I targeted .NET 9 because my Visual Studio version does not support .NET 10. Changing `TargetFramework` to `net10.0` and the EF Core package to `10.0.0` should be all that is needed).
- Needs internet access for NuGet restore and the Bootstrap/jQuery CDNs.

## Database
SQLite is used so data persists across restarts with no manual setup. On first start, `db.Database.EnsureCreated()` creates `tickets.db` and the seeder adds 10 sample tickets (only if the table is empty). Delete `tickets.db` to reset the data.

## Requirements covered
| Area | Status |
|---|---|
| Ticket model, validation, new tickets start Open, Closed is final | Done |
| 10 seeded tickets | Done |
| Service layer with DI, used by MVC, API and Blazor | Done |
| Web API: list with `status`/`search`, get by id, create, change status (404/409/400/201) | Done |
| MVC: list, create (client + server validation, success message), details, view models, CSRF | Done |
| Frontend: debounced search, status filter, inline status change, loading/empty/error states, priority badges with text, responsive layout | Done |
| Blazor bonus: counts per status with Refresh | Done |

## Structure
- `Models/` entity, DTOs, API request models, MVC view models
- `Data/` `AppDbContext` (SQLite) and seeder
- `Services/TicketService` all business logic (default Open, Closed is final, filters, counts), injected into MVC, API and Blazor
- `Controllers/TicketsApiController` REST API; `Controllers/TicketsController` MVC pages (antiforgery on POST)
- `wwwroot/js/tickets.js` list page: debounced search, status filter, inline status change via API, loading/empty/error states
- `Components/StatusCounts.razor` Blazor bonus (count per status + Refresh), embedded in the list page

## API
| Method | Route | Result |
|---|---|---|
| GET | /api/tickets?status=Open&search=text | 200 list (status: Open, InProgress, Closed) |
| GET | /api/tickets/{id} | 200 or 404 |
| POST | /api/tickets | 201, or 400 with validation errors |
| PATCH | /api/tickets/{id}/status  `{"status":"Closed"}` | 200, 404, or 409 if already Closed |

Example:
```
curl -X POST http://localhost:5080/api/tickets -H "Content-Type: application/json" \
  -d '{"title":"Printer down","description":"Office printer offline","customerEmail":"a@b.com","priority":"High"}'
```

## Assumptions
- Any non-Closed ticket may move to any status; only Closed is final.
- Enums are JSON strings; `InProgress` is shown as "In Progress".
- Title search is a case-insensitive "contains". Dates are stored in UTC and shown in local time on the list page.
- Priority and Status are stored as text in the database.

## Not done / with more time
- Automated tests (xUnit for the service, WebApplicationFactory for the API).
- Paging/sorting, EF migrations instead of `EnsureCreated`, optimistic concurrency.
- Blazor counts do not auto-refresh when a status changes in the table (use Refresh).
- Serve Bootstrap/jQuery locally instead of via CDN.
- Authentication and ticket editing/comments.

## Manual checks performed
Fill this in with what you actually tested, for example:
- [ ] Create a ticket with invalid input (client and server validation messages show)
- [ ] Search and status filter without page reload
- [ ] Change a status inline; a Closed ticket cannot be changed (409 from the API)
- [ ] Layout at 375px width

## AI usage
Claude (AI) generated the initial project scaffold and this README. I reviewed the code, ran it, fixed environment issues (SDK/Visual Studio version) and can explain and modify every part.