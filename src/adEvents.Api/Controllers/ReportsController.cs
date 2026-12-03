using System.Security.Claims;
using adEvents.Domain;
using adEvents.Domain.Enums;
using adEvents.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace adEvents.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = $"{Roles.SuperAdmin},{Roles.Organiser}")]
public class ReportsController(AppDbContext db) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole(Roles.SuperAdmin);

        var rows = await db.Events
            .Where(e => isAdmin || e.OrganiserId == userId)
            .OrderBy(e => e.StartsAtUtc)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.Status,
                e.Capacity,
                Confirmed = e.Bookings.Count(b => b.Status == BookingStatus.Confirmed),
                Waitlisted = e.Bookings.Count(b => b.Status == BookingStatus.Waitlisted),
                Cancelled = e.Bookings.Count(b => b.Status == BookingStatus.Cancelled)
            })
            .ToListAsync();

        var perEvent = rows.Select(r => new
        {
            r.Id,
            r.Title,
            Status = r.Status.ToString(),
            r.Capacity,
            r.Confirmed,
            r.Waitlisted,
            r.Cancelled,
            FillPercent = r.Capacity == 0 ? 0 : (int)Math.Round(r.Confirmed * 100.0 / r.Capacity)
        }).ToList();

        return Ok(new
        {
            Totals = new
            {
                Events = rows.Count,
                Published = rows.Count(r => r.Status == EventStatus.Published),
                Confirmed = rows.Sum(r => r.Confirmed),
                Waitlisted = rows.Sum(r => r.Waitlisted),
                Cancelled = rows.Sum(r => r.Cancelled)
            },
            PerEvent = perEvent
        });
    }
}
