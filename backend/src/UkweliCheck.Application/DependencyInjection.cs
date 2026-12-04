using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using UkweliCheck.Application.Features.Claims.Commands.CreateClaim;
using UkweliCheck.Application.Features.Claims.Queries.GetClaims;

namespace UkweliCheck.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateClaimValidator>();
        services.AddScoped<CreateClaimHandler>();
        services.AddScoped<GetClaimsHandler>();
        return services;
    }
}
