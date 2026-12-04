using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UkweliCheck.API.Authorization;
using UkweliCheck.Application.Features.Claims.Commands.CreateClaim;
using UkweliCheck.Application.Features.Claims.Queries.GetClaims;
using UkweliCheck.Domain.Security;

namespace UkweliCheck.API.Controllers;

public record CreateClaimRequest(string ClaimText, string? LanguageCode);

[ApiController]
[Route("api/v1/claims")]
public class ClaimsController : ControllerBase
{
    [HttpGet, HasPermission(Permissions.ClaimsView)]
    public async Task<IActionResult> List([FromServices] GetClaimsHandler h, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => Ok(await h.HandleAsync(new GetClaimsQuery(page, pageSize), ct));

    [HttpPost, HasPermission(Permissions.ClaimsCreate)]
    public async Task<IActionResult> Create([FromServices] CreateClaimHandler h, CreateClaimRequest req, CancellationToken ct)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        Guid? userId = Guid.TryParse(sub, out var g) ? g : null;
        var dto = await h.HandleAsync(new CreateClaimCommand(req.ClaimText, req.LanguageCode, userId), ct);
        return Created($"/api/v1/claims/{dto.Id}", dto);
    }
}
