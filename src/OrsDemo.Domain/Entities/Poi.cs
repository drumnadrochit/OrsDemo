using OrsDemo.Domain.Common;

namespace OrsDemo.Domain.Entities;

public class PoiProperties
{
    public long OsmId { get; init; }
    public string OsmType { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public long CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public string? Street { get; init; }
    public string? HouseNumber { get; init; }
    public string? City { get; init; }
    public string? PostCode { get; init; }
    public string? Country { get; init; }
    public string? Phone { get; init; }
    public string? Website { get; init; }
    public string? OpeningHours { get; init; }
}

/// <summary>
/// Point of Interest domain entity.
/// </summary>
public class Poi : Entity<long>
{
    public double Longitude { get; private set; }
    public double Latitude { get; private set; }
    public PoiProperties Properties { get; private set; } = null!;

    private Poi() { }

    public static Poi Create(long osmId, double lon, double lat, PoiProperties properties)
        => new()
        {
            Id = osmId,
            Longitude = lon,
            Latitude = lat,
            Properties = properties
        };
}
