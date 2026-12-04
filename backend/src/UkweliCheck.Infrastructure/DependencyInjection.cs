using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UkweliCheck.Application.Common.Interfaces;
using UkweliCheck.Infrastructure.AI;
using UkweliCheck.Infrastructure.Identity;
using UkweliCheck.Infrastructure.Persistence;

namespace UkweliCheck.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(config.GetConnectionString("Default")));
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddIdentityCore<ApplicationUser>(o =>
            {
                o.Password.RequiredLength = 10;
                o.User.RequireUniqueEmail = true;
                o.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>();

        services.Configure<JwtOptions>(config.GetSection(JwtOptions.Section));
        services.AddScoped<JwtTokenService>();

        services.Configure<AiServiceOptions>(config.GetSection(AiServiceOptions.Section));
        services.AddHttpClient<IAiServiceClient, AiServiceClient>((sp, http) =>
        {
            var o = config.GetSection(AiServiceOptions.Section).Get<AiServiceOptions>() ?? new AiServiceOptions();
            http.BaseAddress = new Uri(o.BaseUrl.TrimEnd('/') + "/");
            http.Timeout = TimeSpan.FromSeconds(o.TimeoutSeconds);
            if (!string.IsNullOrEmpty(o.ApiKey)) http.DefaultRequestHeaders.Add("X-API-Key", o.ApiKey);
        });

        return services;
    }
}
