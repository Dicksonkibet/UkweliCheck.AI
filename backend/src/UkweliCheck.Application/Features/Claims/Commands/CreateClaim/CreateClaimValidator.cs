using FluentValidation;

namespace UkweliCheck.Application.Features.Claims.Commands.CreateClaim;

public class CreateClaimValidator : AbstractValidator<CreateClaimCommand>
{
    public CreateClaimValidator()
    {
        RuleFor(x => x.ClaimText).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.LanguageCode).MaximumLength(10);
    }
}
