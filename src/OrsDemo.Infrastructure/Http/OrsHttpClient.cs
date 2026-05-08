using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using OrsDemo.Domain.Exceptions;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Http;

/// <summary>
/// Facade over System.Net.Http.HttpClient that handles ORS auth and error mapping.
/// Pattern: Facade (refactoring.guru) — single entry point for all ORS HTTP calls.
/// </summary>
public sealed class OrsHttpClient
{
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = { new FlexibleStringConverter(), new FlexibleDoubleConverter() }
    };

    public OrsHttpClient(HttpClient httpClient) => _http = httpClient;

    [System.Diagnostics.DebuggerNonUserCode]
    public async Task<T> GetAsync<T>(string url, CancellationToken ct = default)
    {
        var response = await _http.GetAsync(url, ct);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct))!;
    }

    [System.Diagnostics.DebuggerNonUserCode]
    public async Task<T> PostAsync<T>(string url, object body, CancellationToken ct = default)
    {
        var content = new StringContent(
            JsonSerializer.Serialize(body, JsonOptions),
            Encoding.UTF8, "application/json");

        var response = await _http.PostAsync(url, content, ct);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct))!;
    }

    [System.Diagnostics.DebuggerNonUserCode]
    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var body = await response.Content.ReadAsStringAsync();
        throw new OrsApiException(
            (int)response.StatusCode,
            $"ORS API error {(int)response.StatusCode}: {body}");
    }
}
