using System.Net.Http.Json;
using System.Text.Json.Serialization;
using UkweliCheck.Application.Common.Interfaces;

namespace UkweliCheck.Infrastructure.AI;

/// <summary>Typed HTTP client for the Python FastAPI service. Responses are untrusted input: validate before persisting.</summary>
public class AiServiceClient : IAiServiceClient
{
    private readonly HttpClient _http;
    public AiServiceClient(HttpClient http) => _http = http;

    private record HealthDto([property: JsonPropertyName("status")] string Status, [property: JsonPropertyName("version")] string Version);
    private record LangDto([property: JsonPropertyName("language")] string Language, [property: JsonPropertyName("confidence")] double Confidence);

    public async Task<AiHealth?> GetHealthAsync(CancellationToken ct = default)
    {
        var dto = await _http.GetFromJsonAsync<HealthDto>("health", ct);
        return dto is null ? null : new AiHealth(dto.Status, dto.Version);
    }

    public async Task<AiLanguageResult?> DetectLanguageAsync(string text, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync("api/v1/language/detect", new { text }, ct);
        resp.EnsureSuccessStatusCode();
        var dto = await resp.Content.ReadFromJsonAsync<LangDto>(cancellationToken: ct);
        return dto is null ? null : new AiLanguageResult(dto.Language, dto.Confidence);
    }
}
