using Microsoft.AspNetCore.Mvc;
using UkweliCheck.Application.Common.Interfaces;

namespace UkweliCheck.API.Controllers;

[ApiController]
[Route("api/v1/system")]
public class SystemController : ControllerBase
{
    private readonly IAiServiceClient _ai;
    public SystemController(IAiServiceClient ai) => _ai = ai;

    /// <summary>Public liveness check that also reports whether the AI service is reachable.</summary>
    [HttpGet("status")]
    public async Task<IActionResult> Status(CancellationToken ct)
    {
        string aiState; string? aiVersion = null;
        try
        {
            var h = await _ai.GetHealthAsync(ct);
            aiState = h?.Status ?? "unknown"; aiVersion = h?.Version;
        }
        catch { aiState = "unreachable"; }

        return Ok(new { api = "ok", ai = aiState, aiVersion, timeUtc = DateTime.UtcNow });
    }
}
