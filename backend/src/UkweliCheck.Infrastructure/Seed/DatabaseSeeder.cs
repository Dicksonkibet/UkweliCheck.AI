using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using UkweliCheck.Domain.Entities;
using UkweliCheck.Domain.Security;
using UkweliCheck.Infrastructure.Identity;
using UkweliCheck.Infrastructure.Persistence;

namespace UkweliCheck.Infrastructure.Seed;

public static class DatabaseSeeder
{
    private static readonly (string Name, string Meaning)[] Verdicts =
    {
        ("True", "Evidence supports the claim"),
        ("Mostly True", "Main claim is supported, with qualifications"),
        ("Misleading", "Some facts are accurate but context distorts the meaning"),
        ("False", "Reliable evidence contradicts the claim"),
        ("Unverified", "Available evidence is insufficient"),
        ("Outdated", "The information was once accurate but is no longer current"),
        ("Satire", "Content is presented as satire"),
        ("Needs Context", "Further explanation is required")
    };

    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var roles = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var config = sp.GetRequiredService<IConfiguration>();
        var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Seeder");

        // Roles + permission claims (idempotent)
        foreach (var (roleName, perms) in Roles.DefaultPermissions)
        {
            var role = await roles.FindByNameAsync(roleName);
            if (role is null)
            {
                role = new IdentityRole<Guid>(roleName);
                await roles.CreateAsync(role);
            }
            var existing = (await roles.GetClaimsAsync(role)).Where(c => c.Type == JwtTokenService.PermissionClaim).Select(c => c.Value).ToHashSet();
            foreach (var p in perms.Where(p => !existing.Contains(p)))
                await roles.AddClaimAsync(role, new Claim(JwtTokenService.PermissionClaim, p));
        }

        // Verdict catalogue
        foreach (var (name, meaning) in Verdicts)
            if (!await db.Verdicts.AnyAsync(v => v.Name == name))
                db.Verdicts.Add(new Verdict { Name = name, Meaning = meaning });
        await db.SaveChangesAsync();

        // Optional bootstrap admin from configuration (dev only; set via env vars)
        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password)
            && await users.FindByEmailAsync(email) is null)
        {
            var admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, FullName = "Platform Admin" };
            var result = await users.CreateAsync(admin, password);
            if (result.Succeeded) await users.AddToRoleAsync(admin, Roles.SuperAdmin);
            else log.LogWarning("Admin seed failed: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
