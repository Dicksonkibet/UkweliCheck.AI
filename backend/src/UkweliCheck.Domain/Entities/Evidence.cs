using UkweliCheck.Domain.Common;
using UkweliCheck.Domain.Enums;

namespace UkweliCheck.Domain.Entities;

/// <summary>Evidence exists independently of any fact-check; it can support many investigations.</summary>
public class EvidenceItem : BaseEntity
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public EvidenceType EvidenceType { get; set; }
    public Guid? SourceId { get; set; }
    public string OriginalUrl { get; set; } = default!;
    public string? DocumentStorageKey { get; set; }
    public DateTime? PublicationDate { get; set; }
    public DateTime CollectedAt { get; set; } = DateTime.UtcNow;
    public string ContentHash { get; set; } = default!;
    public string LanguageCode { get; set; } = "en";
}

public class ClaimEvidence : BaseEntity
{
    public Guid ClaimId { get; set; }
    public Claim Claim { get; set; } = default!;
    public Guid EvidenceItemId { get; set; }
    public EvidenceItem EvidenceItem { get; set; } = default!;
    public EvidenceRelationship Relationship { get; set; }
    public string? RelevantPassage { get; set; }
    public string Explanation { get; set; } = default!;
    public Guid AddedByUserId { get; set; }
}
