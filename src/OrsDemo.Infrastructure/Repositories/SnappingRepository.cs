using System.Text.Json;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class SnappingRepository : ISnappingRepository
{
    private readonly OrsHttpClient _client;

    public SnappingRepository(OrsHttpClient client) => _client = client;

    public async Task<IReadOnlyList<SnappedPoint?>> SnapAsync(
        SnappingRequest request, CancellationToken ct = default)
    {
        var body = new
        {
            locations = request.Locations.Select(c => c.ToArray()).ToList(),
            radius = request.Radius
        };

        var url = $"/v2/snap/{request.Profile.Value}/geojson";
        var response = await _client.PostAsync<OrsSnapResponse>(url, body, ct);

        // Build an indexed result (null for unmatched)
        var indexed = new Dictionary<int, SnappedPoint>();
        if (response.Features is not null)
        {
            foreach (var feature in response.Features)
            {
                if (feature is null) continue;

                var coords = feature.Geometry?.Coordinates.ValueKind == JsonValueKind.Array
                    ? JsonSerializer.Deserialize<double[]>(feature.Geometry.Coordinates) ?? []
                    : Array.Empty<double>();

                var sourceId = feature.Properties?.SourceId ?? 0;
                indexed[sourceId] = SnappedPoint.Create(
                    sourceId,
                    coords.Length > 0 ? coords[0] : 0,
                    coords.Length > 1 ? coords[1] : 0,
                    coords.Length > 2 ? coords[2] : null,
                    feature.Properties?.Distance,
                    feature.Properties?.Name);
            }
        }

        return Enumerable.Range(0, request.Locations.Count)
            .Select(i => indexed.TryGetValue(i, out var pt) ? pt : null)
            .ToList();
    }
}
