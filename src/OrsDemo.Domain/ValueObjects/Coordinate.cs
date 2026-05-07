using OrsDemo.Domain.Exceptions;

namespace OrsDemo.Domain.ValueObjects;

/// <summary>
/// Immutable WGS-84 coordinate value object.
/// Pattern: Value Object (refactoring.guru)
/// </summary>
public sealed class Coordinate : IEquatable<Coordinate>
{
    public double Longitude { get; }
    public double Latitude { get; }

    private Coordinate(double longitude, double latitude)
    {
        Longitude = longitude;
        Latitude = latitude;
    }

    public static Coordinate Create(double longitude, double latitude)
    {
        if (longitude < -180 || longitude > 180 || latitude < -90 || latitude > 90)
            throw new InvalidCoordinateException(longitude, latitude);

        return new Coordinate(longitude, latitude);
    }

    public double[] ToArray() => [Longitude, Latitude];

    public override string ToString() => $"[{Longitude},{Latitude}]";

    public bool Equals(Coordinate? other)
        => other is not null && Longitude == other.Longitude && Latitude == other.Latitude;

    public override bool Equals(object? obj) => Equals(obj as Coordinate);

    public override int GetHashCode() => HashCode.Combine(Longitude, Latitude);
}
