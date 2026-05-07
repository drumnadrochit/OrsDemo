using System.Text.Json;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class GeocodingRepository : IGeocodingRepository
{
    private readonly OrsHttpClient _client;

    public GeocodingRepository(OrsHttpClient client) => _client = client;

    public async Task<IReadOnlyList<GeocodingFeature>> SearchAsync(
        GeocodeSearchRequest request, CancellationToken ct = default)
    {
        var qs = BuildQueryString(new Dictionary<string, string?>
        {
            ["text"]          = request.Text,
            ["size"]          = request.Size?.ToString(),
            ["lang"]          = request.Language,
            ["focus.point.lon"] = request.FocusPoint?.Longitude.ToString(),
            ["focus.point.lat"] = request.FocusPoint?.Latitude.ToString(),
            ["boundary.rect.min_lon"] = request.BoundaryRect?.MinLongitude.ToString(),
            ["boundary.rect.min_lat"] = request.BoundaryRect?.MinLatitude.ToString(),
            ["boundary.rect.max_lon"] = request.BoundaryRect?.MaxLongitude.ToString(),
            ["boundary.rect.max_lat"] = request.BoundaryRect?.MaxLatitude.ToString(),
        });

        var response = await _client.GetAsync<GeoJsonFeatureCollection<OrsGeocodingProperties>>(
            $"/geocode/search{qs}", ct);

        return MapFeatures(response);
    }

    public async Task<IReadOnlyList<GeocodingFeature>> AutocompleteAsync(
        string text, CancellationToken ct = default)
    {
        var qs = BuildQueryString(new Dictionary<string, string?> { ["text"] = text });
        var response = await _client.GetAsync<GeoJsonFeatureCollection<OrsGeocodingProperties>>(
            $"/geocode/autocomplete{qs}", ct);

        return MapFeatures(response);
    }

    public async Task<IReadOnlyList<GeocodingFeature>> StructuredSearchAsync(
        GeocodeStructuredRequest request, CancellationToken ct = default)
    {
        var qs = BuildQueryString(new Dictionary<string, string?>
        {
            ["address"]     = request.Address,
            ["neighbourhood"] = request.Neighbourhood,
            ["borough"]     = request.Borough,
            ["locality"]    = request.Locality,
            ["county"]      = request.County,
            ["region"]      = request.Region,
            ["postalcode"]  = request.PostalCode,
            ["country"]     = request.Country,
            ["size"]        = request.Size?.ToString()
        });

        var response = await _client.GetAsync<GeoJsonFeatureCollection<OrsGeocodingProperties>>(
            $"/geocode/search/structured{qs}", ct);

        return MapFeatures(response);
    }

    public async Task<IReadOnlyList<GeocodingFeature>> ReverseAsync(
        GeocodeReverseRequest request, CancellationToken ct = default)
    {
        var qs = BuildQueryString(new Dictionary<string, string?>
        {
            ["point.lon"] = request.Point.Longitude.ToString(),
            ["point.lat"] = request.Point.Latitude.ToString(),
            ["size"]      = request.Size?.ToString(),
            ["lang"]      = request.Language
        });

        var response = await _client.GetAsync<GeoJsonFeatureCollection<OrsGeocodingProperties>>(
            $"/geocode/reverse{qs}", ct);

        return MapFeatures(response);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static string BuildQueryString(Dictionary<string, string?> parameters)
    {
        var entries = parameters
            .Where(kv => kv.Value is not null)
            .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value!)}");

        var qs = string.Join("&", entries);
        return qs.Length > 0 ? $"?{qs}" : string.Empty;
    }

    private static IReadOnlyList<GeocodingFeature> MapFeatures(
        GeoJsonFeatureCollection<OrsGeocodingProperties> collection)
        => collection.Features?.Select(f =>
        {
            var coords = f.Geometry?.Coordinates.ValueKind == JsonValueKind.Array
                ? JsonSerializer.Deserialize<double[]>(f.Geometry.Coordinates) ?? []
                : Array.Empty<double>();

            var p = f.Properties ?? new OrsGeocodingProperties();

            return GeocodingFeature.Create(
                f.Id ?? p.Id ?? Guid.NewGuid().ToString(),
                coords.Length > 0 ? coords[0] : 0,
                coords.Length > 1 ? coords[1] : 0,
                p.Layer ?? string.Empty,
                p.Source ?? string.Empty,
                p.Confidence ?? 0,
                p.MatchType ?? string.Empty,
                new GeocodingAddress
                {
                    Name = p.Name,
                    HouseNumber = p.HouseNumber,
                    Street = p.Street,
                    Locality = p.Locality,
                    Borough = p.Borough,
                    City = p.City,
                    County = p.County,
                    Region = p.Region,
                    PostalCode = p.PostalCode,
                    Country = p.Country,
                    CountryCode = p.CountryA,
                    Label = p.Label
                });
        }).ToList() ?? [];
}
