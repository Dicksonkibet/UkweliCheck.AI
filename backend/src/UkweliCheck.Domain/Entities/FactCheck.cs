using UkweliCheck.Domain.Common;
using UkweliCheck.Domain.Enums;

namespace UkweliCheck.Domain.Entities;

public class Verdict : BaseEntity
{
    public string Name { get; set; } = default!;       // True, Misleading, False, Unverified...
    public string Meaning { get; set; } = default!;
}

/// <summary>An editorial assessment. Verdicts are human decisions, never AI output.</summary>
public class FactCheck : BaseEntity
{
    public Guid ClaimId { get; set; }
    public Claim Claim { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Summary { get; set; } = string.Empty;
    public string DetailedAnalysis { get; set; } = string.Empty;
    public Guid? VerdictId { get; set; }
    public Verdict? Verdict { get; set; }
    public string? VerdictRationale { get; set; }
    public FactCheckStatus Status { get; set; } = FactCheckStatus.Draft;
    public Guid ResearcherId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public string? Slug { get; set; }

    /// <summary>Integrity rule: a fact-check can only be published once approved by a human.</summary>
    public void Publish(DateTime nowUtc)
    {
        if (Status != FactCheckStatus.Approved)
            throw new InvalidOperationException("Only approved fact-checks can be published.");
        if (VerdictId is null)
            throw new InvalidOperationException("A verdict is required before publishing.");
        Status = FactCheckStatus.Published;
        PublishedAt = nowUtc;
        UpdatedAt = nowUtc;
    }
}

public class AuditLog : BaseEntity
{
    public Guid? UserId { get; set; }
    public string Action { get; set; } = default!;
    public string EntityName { get; set; } = default!;
    public string? EntityId { get; set; }
    public string? OldValues { get; set; }   // JSONB
    public string? NewValues { get; set; }   // JSONB
    public string? IpAddress { get; set; }
}
