namespace OrsDemo.Infrastructure.Http;

public sealed class OrsClientOptions
{
    public const string SectionName = "OpenRouteService";

    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.openrouteservice.org";
    public int TimeoutSeconds { get; set; } = 30;
    public int RetryCount { get; set; } = 3;
}
