using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Factories;
using OrsDemo.Infrastructure.Http;
using Polly;
using Polly.Extensions.Http;

namespace OrsDemo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Options ───────────────────────────────────────────────────────
        var options = configuration
            .GetSection(OrsClientOptions.SectionName)
            .Get<OrsClientOptions>() ?? new OrsClientOptions();

        // Resolve ${ENV_VAR} placeholders (e.g. from appsettings.Development.json)
        if (options.ApiKey.StartsWith("${") && options.ApiKey.EndsWith("}"))
        {
            var envVar = options.ApiKey[2..^1];
            options.ApiKey = Environment.GetEnvironmentVariable(envVar) ?? string.Empty;
        }

        services.Configure<OrsClientOptions>(
            configuration.GetSection(OrsClientOptions.SectionName));

        // ── Polly retry policy ────────────────────────────────────────────
        var retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                options.RetryCount,
                attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));

        // ── Named HttpClient ──────────────────────────────────────────────
        services.AddHttpClient<OrsHttpClient>(client =>
        {
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            client.DefaultRequestHeaders.Add("Authorization", options.ApiKey);
        })
        .AddPolicyHandler(retryPolicy);

        // ── Memory cache ──────────────────────────────────────────────────
        services.AddMemoryCache();

        // ── Repositories (via Factory — Decorator chain) ──────────────────
        services.AddScoped<IDirectionsRepository>(sp =>
            RepositoryFactory.CreateDirectionsRepository(
                sp.GetRequiredService<OrsHttpClient>(),
                sp.GetRequiredService<IMemoryCache>()));

        services.AddScoped<IIsochroneRepository>(sp =>
            RepositoryFactory.CreateIsochroneRepository(
                sp.GetRequiredService<OrsHttpClient>(),
                sp.GetRequiredService<IMemoryCache>()));

        services.AddScoped<IMatrixRepository>(sp =>
            RepositoryFactory.CreateMatrixRepository(
                sp.GetRequiredService<OrsHttpClient>()));

        services.AddScoped<IPoiRepository>(sp =>
            RepositoryFactory.CreatePoiRepository(
                sp.GetRequiredService<OrsHttpClient>()));

        services.AddScoped<IElevationRepository>(sp =>
            RepositoryFactory.CreateElevationRepository(
                sp.GetRequiredService<OrsHttpClient>()));

        services.AddScoped<IGeocodingRepository>(sp =>
            RepositoryFactory.CreateGeocodingRepository(
                sp.GetRequiredService<OrsHttpClient>(),
                sp.GetRequiredService<IMemoryCache>()));

        services.AddScoped<IOptimizationRepository>(sp =>
            RepositoryFactory.CreateOptimizationRepository(
                sp.GetRequiredService<OrsHttpClient>()));

        services.AddScoped<ISnappingRepository>(sp =>
            RepositoryFactory.CreateSnappingRepository(
                sp.GetRequiredService<OrsHttpClient>()));

        services.AddScoped<IExportRepository>(sp =>
            RepositoryFactory.CreateExportRepository(
                sp.GetRequiredService<OrsHttpClient>()));

        return services;
    }
}
