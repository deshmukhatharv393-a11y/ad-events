using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using adEvents.Application.DTOs;
using adEvents.Application.Interfaces;
using adEvents.Domain;
using adEvents.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace adEvents.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(UserManager<ApplicationUser> users, ITokenService tokens) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName.Trim()
        };

        var result = await users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        await users.AddToRoleAsync(user, Roles.Participant);
        return Ok(await BuildResponse(user));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null || !await users.CheckPasswordAsync(user, request.Password))
            return Unauthorized(new { error = "Email or password is incorrect." });

        return Ok(await BuildResponse(user));
    }

        [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        userId = User.FindFirstValue(ClaimTypes.NameIdentifier),
        email = User.FindFirstValue(ClaimTypes.Email),
        name = User.FindFirstValue(ClaimTypes.Name),
        roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value)
    });

    private async Task<AuthResponse> BuildResponse(ApplicationUser user)
    {
        var roles = await users.GetRolesAsync(user);
        var token = tokens.CreateToken(user.Id, user.Email!, user.FullName, roles);
        return new AuthResponse(token, user.Id, user.FullName, user.Email!, roles);
    }
}