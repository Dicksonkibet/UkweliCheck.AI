using Microsoft.EntityFrameworkCore;
using UkweliCheck.Application.Common;
using UkweliCheck.Application.Common.Interfaces;

namespace UkweliCheck.Application.Features.Claims.Queries.GetClaims;

public record GetClaimsQuery(int Page = 1, int PageSize = 20);

public class GetClaimsHandler
{
    private readonly IApplicationDbContext _db;
    public GetClaimsHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<ClaimDto>> HandleAsync(GetClaimsQuery q, CancellationToken ct = default)
    {
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var query = _db.Claims.AsNoTracking().OrderByDescending(c => c.CreatedAt);
        var total = await query.CountAsync(ct);
        var rows = await query.Skip((page - 1) * size).Take(size).ToListAsync(ct);

        var items = rows.Select(c => new ClaimDto(c.Id, c.ClaimText, c.LanguageCode, c.Status.ToString(), c.DetectionMethod.ToString(), c.CreatedAt)).ToList();
        return new PagedResult<ClaimDto>(items, page, size, total);
    }
}
