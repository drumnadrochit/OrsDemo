using OrsDemo.Domain.Entities;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Interfaces;

public class GeocodeSearchRequest
{
    public required string Text { get; init; }
    public int? Size { get; init; } = 10;
    public string? Language { get; init; } = "en";
    public BoundingBox? BoundaryRect { get; init; }
    public Coordinate? FocusPoint { get; init; }
    public IReadOnlyList<string>? Sources { get; init; }
    public IReadOnlyList<string>? Layers { get; init; }
}

public class GeocodeStructuredRequest
{
    public string? Address { get; init; }
    public string? Neighbourhood { get; init; }
    public string? Borough { get; init; }
    public string? Locality { get; init; }
    public string? County { get; init; }
    public string? Region { get; init; }
    public string? PostalCode { get; init; }
    public string? Country { get; init; }
    public int? Size { get; init; } = 10;
}

public class GeocodeReverseRequest
{
    public required Coordinate Point { get; init; }
    public int? Size { get; init; } = 1;
    public IReadOnlyList<string>? Sources { get; init; }
    public IReadOnlyList<string>? Layers { get; init; }
    public string? Language { get; init; } = "en";
    public double? BoundaryCircleRadius { get; init; }
}

public interface IGeocodingRepository
{
    Task<IReadOnlyList<GeocodingFeature>> SearchAsync(GeocodeSearchRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<GeocodingFeature>> AutocompleteAsync(string text, CancellationToken ct = default);
    Task<IReadOnlyList<GeocodingFeature>> StructuredSearchAsync(GeocodeStructuredRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<GeocodingFeature>> ReverseAsync(GeocodeReverseRequest request, CancellationToken ct = default);
}
