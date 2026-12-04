namespace UkweliCheck.Application.Common.Interfaces;

public record AiHealth(string Status, string Version);
public record AiLanguageResult(string Language, double Confidence);

public interface IAiServiceClient
{
    Task<AiHealth?> GetHealthAsync(CancellationToken ct = default);
    Task<AiLanguageResult?> DetectLanguageAsync(string text, CancellationToken ct = default);
}
