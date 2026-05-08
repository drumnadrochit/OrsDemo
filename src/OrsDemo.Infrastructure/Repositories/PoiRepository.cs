using System.Text.Json;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class PoiRepository : IPoiRepository
{
    private readonly OrsHttpClient _client;

    public PoiRepository(OrsHttpClient client) => _client = client;

    public async Task<IReadOnlyList<Poi>> GetPoisAsync(
        PoiRequest request, CancellationToken ct = default)
    {
        var body = new
        {
            request = request.RequestType.ToString().ToLower(),
            geometry = new
            {
                geojson = JsonSerializer.Deserialize<object>(request.Geometry.GeoJson),
                buffer = request.Geometry.Buffer
            },
            filters = new
            {
                category_group_ids = request.CategoryGroupIds?.ToList(),
                category_ids = request.CategoryIds?.ToList()
            },
            limit = request.Limit,
            sortby = request.SortByDistance ? "distance" : "category"
        };

        var response = await _client.PostAsync<GeoJsonFeatureCollection<OrsPoiProperties>>("/pois", body, ct);

        return response.Features?.Select(f =>
        {
            var coords = f.Geometry?.Coordinates.ValueKind == JsonValueKind.Array
                ? JsonSerializer.Deserialize<double[]>(f.Geometry.Coordinates) ?? []
                : Array.Empty<double>();

            var props = f.Properties ?? new OrsPoiProperties();

            return Poi.Create(
                props.OsmId ?? 0,
                coords.Length > 0 ? coords[0] : 0,
                coords.Length > 1 ? coords[1] : 0,
                new PoiProperties
                {
                    OsmId = props.OsmId ?? 0,
                    OsmType = props.OsmType ?? string.Empty,
                    Name = props.Name ?? string.Empty,
                    CategoryId = props.Category?.CategoryId ?? 0,
                    CategoryName = props.Category?.CategoryName ?? string.Empty,
                    Street = props.Address?.Street,
                    HouseNumber = props.Address?.HouseNumber,
                    City = props.Address?.City,
                    PostCode = props.Address?.PostCode,
                    Country = props.Address?.Country,
                    Phone = props.Phone,
                    Website = props.Website,
                    OpeningHours = props.OpeningHours
                });
        }).ToList() ?? [];
    }
}
