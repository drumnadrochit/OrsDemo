using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Interfaces;

public class IsochroneRequest
{
    public required IReadOnlyList<Coordinate> Locations { get; init; }
    public required RouteProfile Profile { get; init; }
    public required IReadOnlyList<double> Range { get; init; }
    public IsochroneRangeType RangeType { get; init; } = IsochroneRangeType.Time;
    public double? Interval { get; init; }
    public bool Smoothing { get; init; } = true;
}

public interface IIsochroneRepository
{
    Task<Isochrone> GetIsochronesAsync(IsochroneRequest request, CancellationToken ct = default);
}
