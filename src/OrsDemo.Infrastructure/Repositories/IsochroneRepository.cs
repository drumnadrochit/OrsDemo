using System.Text.Json;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class IsochroneRepository : IIsochroneRepository
{
    private readonly OrsHttpClient _client;

    public IsochroneRepository(OrsHttpClient client) => _client = client;

    public async Task<Isochrone> GetIsochronesAsync(
        IsochroneRequest request, CancellationToken ct = default)
    {
        var body = new
        {
            locations = request.Locations.Select(c => c.ToArray()).ToList(),
            range = request.Range.ToList(),
            range_type = request.RangeType.ToString().ToLower(),
            interval = request.Interval,
            smoothing = request.Smoothing ? 25 : (int?)null
        };

        var url = $"/v2/isochrones/{request.Profile.Value}";
        var response = await _client.PostAsync<GeoJsonFeatureCollection<OrsIsochroneProperties>>(url, body, ct);

        var features = response.Features?.Select(f =>
        {
            var coords = new List<double[][]>();
            if (f.Geometry?.Coordinates.ValueKind == JsonValueKind.Array)
                coords = JsonSerializer.Deserialize<List<double[][]>>(f.Geometry.Coordinates) ?? [];

            return new IsochroneFeature
            {
                Area = f.Properties?.Area ?? 0,
                ReachFactor = f.Properties?.ReachFactor ?? 0,
                TotalPopulation = f.Properties?.TotalPop ?? 0,
                Value = f.Properties?.Value ?? 0,
                RangeType = f.Properties?.RangeType ?? string.Empty,
                Coordinates = coords
            };
        }).ToList() ?? [];

        return Isochrone.Create(request.Profile.Value, features, response.Bbox ?? []);
    }
}
