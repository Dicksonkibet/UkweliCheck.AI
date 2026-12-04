using UkweliCheck.Domain.Common;
using UkweliCheck.Domain.Enums;

namespace UkweliCheck.Domain.Entities;

/// <summary>A public information source. Deliberately has NO universal credibility score.</summary>
public class Source : BaseEntity
{
    public string Name { get; set; } = default!;
    public string WebsiteUrl { get; set; } = default!;
    public SourceType SourceType { get; set; }
    public string CountryCode { get; set; } = "KE";
    public string LanguageCode { get; set; } = "en";
    public string? FeedUrl { get; set; }
    public CollectionMethod CollectionMethod { get; set; }
    public string? ReliabilityNotes { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Article> Articles { get; set; } = new List<Article>();
}
