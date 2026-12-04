using FluentValidation;
using UkweliCheck.Application.Common.Interfaces;
using UkweliCheck.Domain.Entities;
using UkweliCheck.Domain.Enums;

namespace UkweliCheck.Application.Features.Claims.Commands.CreateClaim;

public class CreateClaimHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IAiServiceClient _ai;
    private readonly IValidator<CreateClaimCommand> _validator;

    public CreateClaimHandler(IApplicationDbContext db, IAiServiceClient ai, IValidator<CreateClaimCommand> validator)
    {
        _db = db; _ai = ai; _validator = validator;
    }

    public async Task<ClaimDto> HandleAsync(CreateClaimCommand command, CancellationToken ct = default)
    {
        await _validator.ValidateAndThrowAsync(command, ct);

        var language = command.LanguageCode;
        if (string.IsNullOrWhiteSpace(language))
        {
            // AI is optional help: if it is down, we fall back and carry on.
            try { language = (await _ai.DetectLanguageAsync(command.ClaimText, ct))?.Language; }
            catch { /* AI failure must never block human workflows */ }
        }

        var claim = new Claim
        {
            ClaimText = command.ClaimText.Trim(),
            NormalizedText = command.ClaimText.Trim(),   // replaced by AI normalisation in Phase 3
            LanguageCode = language ?? "en",
            SubmittedByUserId = command.SubmittedByUserId,
            DetectionMethod = command.SubmittedByUserId is null ? DetectionMethod.Imported : DetectionMethod.UserSubmitted,
            Status = ClaimStatus.New
        };

        _db.Claims.Add(claim);
        await _db.SaveChangesAsync(ct);

        return new ClaimDto(claim.Id, claim.ClaimText, claim.LanguageCode, claim.Status.ToString(), claim.DetectionMethod.ToString(), claim.CreatedAt);
    }
}
