using System.Text.Json;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class DirectionsRepository : IDirectionsRepository
{
    private readonly OrsHttpClient _client;

    public DirectionsRepository(OrsHttpClient client) => _client = client;

    public async Task<IReadOnlyList<Route>> GetDirectionsAsync(
        DirectionsRequest request, CancellationToken ct = default)
    {
        var body = new
        {
            coordinates = request.Coordinates.Select(c => c.ToArray()).ToList(),
            alternative_routes = request.AlternativeRoutes ? new { share_factor = 0.6, target_count = 3 } : null,
            language = request.Language,
            instructions = request.Instructions,
            geometry = request.Geometry,
            units = request.Units
        };

        var url = $"/v2/directions/{request.Profile.Value}/geojson";
        var response = await _client.PostAsync<OrsDirectionsResponse>(url, body, ct);

        return response.Features?
            .Select(f => MapRoute(f, request.Profile.Value, response.Bbox ?? []))
            .ToList() ?? [];
    }

    private static Route MapRoute(OrsRouteFeature feature, string profile, double[] bbox)
    {
        var coords = new List<double[]>();
        if (feature.Geometry?.Coordinates.ValueKind == JsonValueKind.Array)
            coords = JsonSerializer.Deserialize<List<double[]>>(feature.Geometry.Coordinates) ?? [];

        var summary = new RouteSummary
        {
            Distance = feature.Properties?.Summary?.Distance ?? 0,
            Duration = feature.Properties?.Summary?.Duration ?? 0,
            Ascent   = feature.Properties?.Summary?.Ascent,
            Descent  = feature.Properties?.Summary?.Descent
        };

        var segments = feature.Properties?.Segments?.Select(s => new RouteSegment
        {
            Distance = s.Distance,
            Duration = s.Duration,
            Steps = s.Steps?.Select(st => new RouteSegmentStep
            {
                Distance    = st.Distance,
                Duration    = st.Duration,
                Type        = st.Type,
                Instruction = st.Instruction,
                Name        = st.Name,
                WayPoints   = st.WayPoints ?? []
            }).ToList() ?? []
        }).ToList() ?? [];

        var featureBbox = feature.Bbox ?? bbox;
        var wayPoints   = feature.Properties?.WayPoints ?? [];

        return Route.Create(summary, segments, coords, featureBbox, wayPoints, profile);
    }
}
