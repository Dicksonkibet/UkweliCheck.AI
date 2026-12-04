namespace UkweliCheck.Infrastructure.AI;

public class AiServiceOptions
{
    public const string Section = "Ai";
    public string BaseUrl { get; set; } = "http://localhost:8000";
    public string ApiKey { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}
