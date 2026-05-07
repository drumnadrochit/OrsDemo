using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Interfaces;

public class MatrixRequest
{
    public required IReadOnlyList<Coordinate> Locations { get; init; }
    public required RouteProfile Profile { get; init; }
    public IReadOnlyList<int>? Sources { get; init; }
    public IReadOnlyList<int>? Destinations { get; init; }
    public IReadOnlyList<MatrixMetric> Metrics { get; init; } = [MatrixMetric.Duration];
    public string? Units { get; init; } = "m";
}

public interface IMatrixRepository
{
    Task<MatrixResult> GetMatrixAsync(MatrixRequest request, CancellationToken ct = default);
}
