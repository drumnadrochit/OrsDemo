using OrsDemo.Domain.Entities;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Interfaces;

public class DirectionsRequest
{
    public required IReadOnlyList<Coordinate> Coordinates { get; init; }
    public required RouteProfile Profile { get; init; }
    public bool AlternativeRoutes { get; init; }
    public string? Language { get; init; } = "en";
    public bool Instructions { get; init; } = true;
    public bool Geometry { get; init; } = true;
    public string? Units { get; init; } = "m";
}

/// <summary>
/// ISP – repository interface scoped to directions only.
/// </summary>
public interface IDirectionsRepository
{
    Task<IReadOnlyList<Route>> GetDirectionsAsync(DirectionsRequest request, CancellationToken ct = default);
}
