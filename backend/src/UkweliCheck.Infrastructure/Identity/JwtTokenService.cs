using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace UkweliCheck.Infrastructure.Identity;

public record TokenResult(string AccessToken, DateTime ExpiresAtUtc);

public class JwtTokenService
{
    public const string PermissionClaim = "permission";
    private readonly JwtOptions _opts;
    private readonly UserManager<ApplicationUser> _users;
    private readonly RoleManager<IdentityRole<Guid>> _roles;

    public JwtTokenService(IOptions<JwtOptions> opts, UserManager<ApplicationUser> users, RoleManager<IdentityRole<Guid>> roles)
    {
        _opts = opts.Value; _users = users; _roles = roles;
    }

    public async Task<TokenResult> CreateAsync(ApplicationUser user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new("name", user.FullName)
        };

        var permissions = new HashSet<string>();
        foreach (var roleName in await _users.GetRolesAsync(user))
        {
            claims.Add(new Claim(ClaimTypes.Role, roleName));
            var role = await _roles.FindByNameAsync(roleName);
            if (role is null) continue;
            foreach (var rc in await _roles.GetClaimsAsync(role))
                if (rc.Type == PermissionClaim) permissions.Add(rc.Value);
        }
        claims.AddRange(permissions.Select(p => new Claim(PermissionClaim, p)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opts.Key));
        var expires = DateTime.UtcNow.AddMinutes(_opts.AccessTokenMinutes);
        var token = new JwtSecurityToken(_opts.Issuer, _opts.Audience, claims, expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new TokenResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
