using UkweliCheck.Domain.Common;
using UkweliCheck.Domain.Enums;

namespace UkweliCheck.Domain.Entities;

/// <summary>A claim exists independently of any one article.</summary>
public class Claim : BaseEntity
{
    public string ClaimText { get; set; } = default!;
    public string NormalizedText { get; set; } = default!;
    public string LanguageCode { get; set; } = "en";
    public Guid? SubmittedByUserId { get; set; }
    public DetectionMethod DetectionMethod { get; set; }
    public ClaimStatus Status { get; set; } = ClaimStatus.New;
    public ICollection<ClaimEvidence> Evidence { get; set; } = new List<ClaimEvidence>();
    public ICollection<FactCheck> FactChecks { get; set; } = new List<FactCheck>();
}

public class ArticleClaim : BaseEntity
{
    public Guid ArticleId { get; set; }
    public Guid ClaimId { get; set; }
    public string OriginalText { get; set; } = default!;
    public int StartPosition { get; set; }
    public int EndPosition { get; set; }
    /// <summary>Model confidence that this is a factual claim. NOT a truth score.</summary>
    public double ExtractionConfidence { get; set; }
}
