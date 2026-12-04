namespace UkweliCheck.Infrastructure.Identity;

public class JwtOptions
{
    public const string Section = "Jwt";
    public string Issuer { get; set; } = "ukwelicheck-api";
    public string Audience { get; set; } = "ukwelicheck-clients";
    public string Key { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 30;
}
