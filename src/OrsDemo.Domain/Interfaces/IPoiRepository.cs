using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Interfaces;

public class PoiRequest
{
    public required PoiRequestType RequestType { get; init; }
    public required PoiGeometry Geometry { get; init; }
    public IReadOnlyList<int>? CategoryGroupIds { get; init; }
    public IReadOnlyList<int>? CategoryIds { get; init; }
    public int? Limit { get; init; } = 200;
    public bool SortByDistance { get; init; }
}

public class PoiGeometry
{
    public required string GeoJson { get; init; }  // raw GeoJSON string for flexibility
    public required double Buffer { get; init; }   // metres
}

public interface IPoiRepository
{
    Task<IReadOnlyList<Poi>> GetPoisAsync(PoiRequest request, CancellationToken ct = default);
}
