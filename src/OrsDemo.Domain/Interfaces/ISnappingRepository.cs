using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Interfaces;

public class SnappingRequest
{
    public required IReadOnlyList<Coordinate> Locations { get; init; }
    public required RouteProfile Profile { get; init; }
    public double Radius { get; init; } = 350;
    public SnappingFormat Format { get; init; } = SnappingFormat.GeoJson;
}

public interface ISnappingRepository
{
    Task<IReadOnlyList<SnappedPoint?>> SnapAsync(SnappingRequest request, CancellationToken ct = default);
}
