using OrsDemo.Domain.Common;

namespace OrsDemo.Domain.Entities;

public class GeocodingAddress
{
    public string? Name { get; init; }
    public string? HouseNumber { get; init; }
    public string? Street { get; init; }
    public string? Locality { get; init; }
    public string? Borough { get; init; }
    public string? City { get; init; }
    public string? County { get; init; }
    public string? Region { get; init; }
    public string? PostalCode { get; init; }
    public string? Country { get; init; }
    public string? CountryCode { get; init; }
    public string? Label { get; init; }
}

public class GeocodingFeature : Entity<string>
{
    public double Longitude { get; private set; }
    public double Latitude { get; private set; }
    public string Layer { get; private set; } = string.Empty;
    public string Source { get; private set; } = string.Empty;
    public double Confidence { get; private set; }
    public string MatchType { get; private set; } = string.Empty;
    public double Distance { get; private set; }
    public double Accuracy { get; private set; }
    public GeocodingAddress Address { get; private set; } = null!;

    private GeocodingFeature() { }

    public static GeocodingFeature Create(
        string id,
        double lon, double lat,
        string layer, string source,
        double confidence, string matchType,
        GeocodingAddress address)
        => new()
        {
            Id = id,
            Longitude = lon,
            Latitude = lat,
            Layer = layer,
            Source = source,
            Confidence = confidence,
            MatchType = matchType,
            Address = address
        };
}
