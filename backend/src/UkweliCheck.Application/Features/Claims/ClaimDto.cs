namespace UkweliCheck.Application.Features.Claims;

public record ClaimDto(Guid Id, string ClaimText, string LanguageCode, string Status, string DetectionMethod, DateTime CreatedAt);
