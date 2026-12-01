using System.Security.Claims;
using adEvents.Application.DTOs;
using adEvents.Application.Interfaces;
using adEvents.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace adEvents.Api.Controllers;

[ApiController]
[Route("api/events")]
[Authorize]
public class EventsController(IEventService events) : ControllerBase
{
    private const string Staff = $"{Roles.SuperAdmin},{Roles.Organiser}";

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool IsSuperAdmin => User.IsInRole(Roles.SuperAdmin);
    private bool IsParticipant => !IsSuperAdmin && !User.IsInRole(Roles.Organiser);

    [HttpGet]
    public async Task<IActionResult> List() =>
        Ok(await events.ListAsync(IsParticipant));

    [HttpGet("categories")]
    public async Task<IActionResult> Categories() =>
        Ok((await events.ListCategoriesAsync()).Select(c => new { c.Id, c.Name }));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) =>
        Ok(await events.GetAsync(id, IsParticipant));

    [HttpPost]
    [Authorize(Roles = Staff)]
    public async Task<IActionResult> Create(CreateEventRequest request)
    {
        var created = await events.CreateAsync(request, UserId);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Staff)]
    public async Task<IActionResult> Update(int id, UpdateEventRequest request) =>
        Ok(await events.UpdateAsync(id, request, UserId, IsSuperAdmin));

    [HttpPost("{id:int}/publish")]
    [Authorize(Roles = Staff)]
    public async Task<IActionResult> Publish(int id) =>
        Ok(await events.PublishAsync(id, UserId, IsSuperAdmin));

    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = Staff)]
    public async Task<IActionResult> Cancel(int id) =>
        Ok(await events.CancelAsync(id, UserId, IsSuperAdmin));
}