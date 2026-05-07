using OrsDemo.Domain.Common;

namespace OrsDemo.Domain.Entities;

public class ElevationPoint : Entity<Guid>
{
    public double Longitude { get; private set; }
    public double Latitude { get; private set; }
    public double Elevation { get; private set; }

    private ElevationPoint() { }

    public static ElevationPoint Create(double lon, double lat, double elevation)
        => new() { Id = Guid.NewGuid(), Longitude = lon, Latitude = lat, Elevation = elevation };
}

public class ElevationLineResult : Entity<Guid>
{
    public IReadOnlyList<double[]> Coordinates { get; private set; } = [];

    private ElevationLineResult() { }

    public static ElevationLineResult Create(IReadOnlyList<double[]> coordinates)
        => new() { Id = Guid.NewGuid(), Coordinates = coordinates };
}
