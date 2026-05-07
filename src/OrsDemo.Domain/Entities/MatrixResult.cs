using OrsDemo.Domain.Common;

namespace OrsDemo.Domain.Entities;

/// <summary>
/// Distance/duration matrix result.
/// </summary>
public class MatrixResult : Entity<Guid>
{
    public IReadOnlyList<IReadOnlyList<double?>> Durations { get; private set; } = [];
    public IReadOnlyList<IReadOnlyList<double?>> Distances { get; private set; } = [];
    public IReadOnlyList<double[]> Destinations { get; private set; } = [];
    public IReadOnlyList<double[]> Sources { get; private set; } = [];
    public string Profile { get; private set; } = string.Empty;

    private MatrixResult() { }

    public static MatrixResult Create(
        string profile,
        IReadOnlyList<IReadOnlyList<double?>> durations,
        IReadOnlyList<IReadOnlyList<double?>> distances,
        IReadOnlyList<double[]> sources,
        IReadOnlyList<double[]> destinations)
        => new()
        {
            Id = Guid.NewGuid(),
            Profile = profile,
            Durations = durations,
            Distances = distances,
            Sources = sources,
            Destinations = destinations
        };
}
