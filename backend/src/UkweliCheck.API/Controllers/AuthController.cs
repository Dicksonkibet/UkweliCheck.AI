using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UkweliCheck.Domain.Security;
using UkweliCheck.Infrastructure.Identity;

namespace UkweliCheck.API.Controllers;

public record RegisterRequest([Required, MaxLength(200)] string FullName, [Required, EmailAddress] string Email, [Required] string Password);
public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly JwtTokenService _tokens;
    public AuthController(UserManager<ApplicationUser> users, JwtTokenService tokens) { _users = users; _tokens = tokens; }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var user = new ApplicationUser { UserName = req.Email, Email = req.Email, FullName = req.FullName };
        var result = await _users.CreateAsync(user, req.Password);
        if (!result.Succeeded) return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        await _users.AddToRoleAsync(user, Roles.PublicUser);   // privileged roles are assigned by admins only
        return Created($"/api/v1/users/{user.Id}", new { user.Id, user.Email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _users.FindByEmailAsync(req.Email);
        if (user is null || !user.IsActive) return Unauthorized(new { title = "Invalid credentials" });
        if (await _users.IsLockedOutAsync(user)) return StatusCode(423, new { title = "Account locked. Try again later." });

        if (!await _users.CheckPasswordAsync(user, req.Password))
        {
            await _users.AccessFailedAsync(user);
            return Unauthorized(new { title = "Invalid credentials" });
        }
        await _users.ResetAccessFailedCountAsync(user);

        var token = await _tokens.CreateAsync(user);
        return Ok(new { accessToken = token.AccessToken, expiresAtUtc = token.ExpiresAtUtc });
    }

    [Authorize, HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        id = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub"),
        name = User.FindFirstValue("name"),
        email = User.FindFirstValue("email") ?? User.FindFirstValue(ClaimTypes.Email),
        roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value),
        permissions = User.FindAll("permission").Select(c => c.Value)
    });
}
