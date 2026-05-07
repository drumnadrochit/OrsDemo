namespace OrsDemo.Domain.ValueObjects;

/// <summary>
/// Bounding box value object. Coordinates: [minLon, minLat, maxLon, maxLat].
/// </summary>
public sealed class BoundingBox : IEquatable<BoundingBox>
{
    public double MinLongitude { get; }
    public double MinLatitude { get; }
    public double MaxLongitude { get; }
    public double MaxLatitude { get; }

    public BoundingBox(double minLon, double minLat, double maxLon, double maxLat)
    {
        MinLongitude = minLon;
        MinLatitude = minLat;
        MaxLongitude = maxLon;
        MaxLatitude = maxLat;
    }

    public double[] ToArray() => [MinLongitude, MinLatitude, MaxLongitude, MaxLatitude];

    public bool Equals(BoundingBox? other)
        => other is not null
           && MinLongitude == other.MinLongitude && MinLatitude == other.MinLatitude
           && MaxLongitude == other.MaxLongitude && MaxLatitude == other.MaxLatitude;

    public override bool Equals(object? obj) => Equals(obj as BoundingBox);
    public override int GetHashCode()
        => HashCode.Combine(MinLongitude, MinLatitude, MaxLongitude, MaxLatitude);
}
