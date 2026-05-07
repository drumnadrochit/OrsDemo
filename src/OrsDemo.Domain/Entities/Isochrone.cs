using OrsDemo.Domain.Common;

namespace OrsDemo.Domain.Entities;

public class IsochroneFeature
{
    public double Area { get; init; }
    public double ReachFactor { get; init; }
    public double TotalPopulation { get; init; }
    public double Value { get; init; }
    public string RangeType { get; init; } = string.Empty;
    public IReadOnlyList<double[][]> Coordinates { get; init; } = [];
}

/// <summary>
/// Reachability area result from the Isochrones service.
/// </summary>
public class Isochrone : Entity<Guid>
{
    public string Profile { get; private set; } = string.Empty;
    public IReadOnlyList<IsochroneFeature> Features { get; private set; } = [];
    public double[] BoundingBox { get; private set; } = [];

    private Isochrone() { }

    public static Isochrone Create(
        string profile,
        IReadOnlyList<IsochroneFeature> features,
        double[] boundingBox)
        => new()
        {
            Id = Guid.NewGuid(),
            Profile = profile,
            Features = features,
            BoundingBox = boundingBox
        };
}
