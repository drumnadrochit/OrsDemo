using System.Text.Json;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class ElevationRepository : IElevationRepository
{
    private readonly OrsHttpClient _client;

    public ElevationRepository(OrsHttpClient client) => _client = client;

    public async Task<ElevationPoint> GetElevationPointAsync(
        ElevationPointRequest request, CancellationToken ct = default)
    {
        var body = new
        {
            format_in = "point",
            format_out = "geojson",
            geometry = new[] { request.Point.Longitude, request.Point.Latitude }
        };

        var response = await _client.PostAsync<OrsElevationPointResponse>("/elevation/point", body, ct);

        var coords = response.Geometry?.Coordinates.ValueKind == JsonValueKind.Array
            ? JsonSerializer.Deserialize<double[]>(response.Geometry.Coordinates) ?? []
            : Array.Empty<double>();

        return ElevationPoint.Create(
            coords.Length > 0 ? coords[0] : 0,
            coords.Length > 1 ? coords[1] : 0,
            coords.Length > 2 ? coords[2] : 0);
    }

    public async Task<ElevationLineResult> GetElevationLineAsync(
        ElevationLineRequest request, CancellationToken ct = default)
    {
        var body = new
        {
            format_in = "polyline",
            format_out = "geojson",
            geometry = request.Geometry.Select(c => c.ToArray()).ToList()
        };

        var response = await _client.PostAsync<OrsElevationLineResponse>("/elevation/line", body, ct);

        var coords = response.Geometry?.Coordinates.ValueKind == JsonValueKind.Array
            ? JsonSerializer.Deserialize<List<double[]>>(response.Geometry.Coordinates) ?? []
            : new List<double[]>();

        return ElevationLineResult.Create(coords);
    }
}
