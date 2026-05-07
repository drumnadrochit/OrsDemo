using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Interfaces;

public class ElevationPointRequest
{
    public required Coordinate Point { get; init; }
    public ElevationFormatType FormatIn { get; init; } = ElevationFormatType.Point;
    public ElevationFormatType FormatOut { get; init; } = ElevationFormatType.GeoJson;
}

public class ElevationLineRequest
{
    public required IReadOnlyList<Coordinate> Geometry { get; init; }
    public ElevationFormatType FormatIn { get; init; } = ElevationFormatType.Polyline;
    public ElevationFormatType FormatOut { get; init; } = ElevationFormatType.GeoJson;
}

public interface IElevationRepository
{
    Task<ElevationPoint> GetElevationPointAsync(ElevationPointRequest request, CancellationToken ct = default);
    Task<ElevationLineResult> GetElevationLineAsync(ElevationLineRequest request, CancellationToken ct = default);
}
