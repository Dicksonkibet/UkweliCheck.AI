using UkweliCheck.Domain.Common;
using UkweliCheck.Domain.Enums;

namespace UkweliCheck.Domain.Entities;

public class Article : BaseEntity
{
    public Guid SourceId { get; set; }
    public Source Source { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string OriginalUrl { get; set; } = default!;
    public string? Author { get; set; }
    public DateTime? PublishedAt { get; set; }          // original publication date
    public DateTime CollectedAt { get; set; } = DateTime.UtcNow; // when WE collected it
    public string LanguageCode { get; set; } = "en";
    public string ContentText { get; set; } = default!;
    public string ContentHash { get; set; } = default!;
    public ProcessingStatus ProcessingStatus { get; set; } = ProcessingStatus.Pending;
    public bool IsArchived { get; set; }
}
