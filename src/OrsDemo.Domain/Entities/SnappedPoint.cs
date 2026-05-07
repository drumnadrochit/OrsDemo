using OrsDemo.Domain.Common;

namespace OrsDemo.Domain.Entities;

public class SnappedPoint : Entity<int>
{
    public double Longitude { get; private set; }
    public double Latitude { get; private set; }
    public double? Elevation { get; private set; }
    public double? Distance { get; private set; }
    public string? Name { get; private set; }

    private SnappedPoint() { }

    public static SnappedPoint Create(
        int sourceId, double lon, double lat,
        double? elevation, double? distance, string? name)
        => new()
        {
            Id = sourceId,
            Longitude = lon,
            Latitude = lat,
            Elevation = elevation,
            Distance = distance,
            Name = name
        };
}
