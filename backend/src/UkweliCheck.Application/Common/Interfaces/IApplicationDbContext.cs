using Microsoft.EntityFrameworkCore;
using UkweliCheck.Domain.Entities;

namespace UkweliCheck.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Source> Sources { get; }
    DbSet<Article> Articles { get; }
    DbSet<Claim> Claims { get; }
    DbSet<ArticleClaim> ArticleClaims { get; }
    DbSet<EvidenceItem> EvidenceItems { get; }
    DbSet<ClaimEvidence> ClaimEvidence { get; }
    DbSet<Verdict> Verdicts { get; }
    DbSet<FactCheck> FactChecks { get; }
    DbSet<AuditLog> AuditLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
