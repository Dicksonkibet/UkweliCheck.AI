namespace UkweliCheck.Application.Features.Claims.Commands.CreateClaim;

public record CreateClaimCommand(string ClaimText, string? LanguageCode, Guid? SubmittedByUserId);
