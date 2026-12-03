using System.Security.Claims;
using adEvents.Application.Interfaces;
using adEvents.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace adEvents.Api.Controllers;

[ApiController]
[Authorize]
public class BookingsController(IBookingService bookings) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("api/events/{eventId:int}/book")]
    [Authorize(Roles = Roles.Participant)]
    public async Task<IActionResult> Book(int eventId) =>
        Ok(await bookings.BookAsync(eventId, UserId));

    [HttpPost("api/bookings/{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id) =>
        Ok(await bookings.CancelAsync(id, UserId));

    [HttpGet("api/bookings/mine")]
    public async Task<IActionResult> Mine() =>
        Ok(await bookings.MineAsync(UserId));

    [HttpGet("api/events/{eventId:int}/bookings")]
    [Authorize(Roles = $"{Roles.SuperAdmin},{Roles.Organiser}")]
    public async Task<IActionResult> ForEvent(int eventId) =>
        Ok(await bookings.ForEventAsync(eventId, UserId, User.IsInRole(Roles.SuperAdmin)));
}
