using Microsoft.Extensions.Caching.Memory;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;

namespace OrsDemo.Infrastructure.Decorators;

/// <summary>
/// Caching decorator for IIsochroneRepository.
/// Pattern: Decorator (refactoring.guru).
/// </summary>
public sealed class CachingIsochroneRepository : IIsochroneRepository
{
    private readonly IIsochroneRepository _inner;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

    public CachingIsochroneRepository(IIsochroneRepository inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<Isochrone> GetIsochronesAsync(IsochroneRequest request, CancellationToken ct = default)
    {
        var key = $"iso:{request.Profile.Value}:{string.Join("|", request.Locations.Select(c => c.ToString()))}:{string.Join(",", request.Range)}:{request.RangeType}";
        if (_cache.TryGetValue(key, out Isochrone? cached)) return cached!;
        var result = await _inner.GetIsochronesAsync(request, ct);
        _cache.Set(key, result, CacheTtl);
        return result;
    }
}

/// <summary>
/// Caching decorator for IGeocodingRepository.
/// Pattern: Decorator (refactoring.guru).
/// </summary>
public sealed class CachingGeocodingRepository : IGeocodingRepository
{
    private readonly IGeocodingRepository _inner;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromHours(1);

    public CachingGeocodingRepository(IGeocodingRepository inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<IReadOnlyList<GeocodingFeature>> SearchAsync(GeocodeSearchRequest request, CancellationToken ct = default)
    {
        var key = $"geo:search:{request.Text}:{request.Size}:{request.Language}";
        if (_cache.TryGetValue(key, out IReadOnlyList<GeocodingFeature>? cached)) return cached!;
        var result = await _inner.SearchAsync(request, ct);
        _cache.Set(key, result, CacheTtl);
        return result;
    }

    public Task<IReadOnlyList<GeocodingFeature>> AutocompleteAsync(string text, CancellationToken ct = default)
    {
        // Autocomplete is too dynamic to cache usefully
        return _inner.AutocompleteAsync(text, ct);
    }

    public async Task<IReadOnlyList<GeocodingFeature>> StructuredSearchAsync(GeocodeStructuredRequest request, CancellationToken ct = default)
    {
        var key = $"geo:structured:{request.Address}:{request.Locality}:{request.Country}:{request.PostalCode}";
        if (_cache.TryGetValue(key, out IReadOnlyList<GeocodingFeature>? cached)) return cached!;
        var result = await _inner.StructuredSearchAsync(request, ct);
        _cache.Set(key, result, CacheTtl);
        return result;
    }

    public async Task<IReadOnlyList<GeocodingFeature>> ReverseAsync(GeocodeReverseRequest request, CancellationToken ct = default)
    {
        var key = $"geo:reverse:{request.Point}:{request.Size}:{request.Language}";
        if (_cache.TryGetValue(key, out IReadOnlyList<GeocodingFeature>? cached)) return cached!;
        var result = await _inner.ReverseAsync(request, ct);
        _cache.Set(key, result, CacheTtl);
        return result;
    }
}
