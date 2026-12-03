using System.Security.Claims;
using adEvents.Application.Exceptions;
using adEvents.Domain;
using adEvents.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace adEvents.Api.Controllers;

public record SetRoleRequest(string Role);

[ApiController]
[Route("api/users")]
[Authorize(Roles = Roles.SuperAdmin)]
public class UsersController(UserManager<ApplicationUser> users) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var all = await users.Users.OrderBy(u => u.Email).ToListAsync();
        var result = new List<object>();
        foreach (var u in all)
            result.Add(new { u.Id, u.FullName, u.Email, Roles = await users.GetRolesAsync(u) });
        return Ok(result);
    }

    [HttpPut("{id}/role")]
    public async Task<IActionResult> SetRole(string id, SetRoleRequest request)
    {
        string[] allowed = [Roles.SuperAdmin, Roles.Organiser, Roles.Participant];
        if (!allowed.Contains(request.Role))
            throw new DomainException("Unknown role.");

        var user = await users.FindByIdAsync(id)
                   ?? throw new NotFoundException("User not found.");
        if (user.Id == User.FindFirstValue(ClaimTypes.NameIdentifier))
            throw new DomainException("You cannot change your own role.");

        await users.RemoveFromRolesAsync(user, await users.GetRolesAsync(user));
        await users.AddToRoleAsync(user, request.Role);
        return Ok(new { user.Id, user.Email, request.Role });
    }
}
