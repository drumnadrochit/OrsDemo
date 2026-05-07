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

    public Task<Isochrone> GetIsochronesAsync(IsochroneRequest request, CancellationToken ct = default)
    {
        var key = $"iso:{request.Profile.Value}:{string.Join("|", request.Locations.Select(c => c.ToString()))}:{string.Join(",", request.Range)}:{request.RangeType}";
        return _cache.GetOrCreateAsync(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTtl;
            return _inner.GetIsochronesAsync(request, ct);
        })!;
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

    public Task<IReadOnlyList<GeocodingFeature>> SearchAsync(GeocodeSearchRequest request, CancellationToken ct = default)
    {
        var key = $"geo:search:{request.Text}:{request.Size}:{request.Language}";
        return _cache.GetOrCreateAsync(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTtl;
            return _inner.SearchAsync(request, ct);
        })!;
    }

    public Task<IReadOnlyList<GeocodingFeature>> AutocompleteAsync(string text, CancellationToken ct = default)
    {
        // Autocomplete is too dynamic to cache usefully
        return _inner.AutocompleteAsync(text, ct);
    }

    public Task<IReadOnlyList<GeocodingFeature>> StructuredSearchAsync(GeocodeStructuredRequest request, CancellationToken ct = default)
    {
        var key = $"geo:structured:{request.Address}:{request.Locality}:{request.Country}:{request.PostalCode}";
        return _cache.GetOrCreateAsync(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTtl;
            return _inner.StructuredSearchAsync(request, ct);
        })!;
    }

    public Task<IReadOnlyList<GeocodingFeature>> ReverseAsync(GeocodeReverseRequest request, CancellationToken ct = default)
    {
        var key = $"geo:reverse:{request.Point}:{request.Size}:{request.Language}";
        return _cache.GetOrCreateAsync(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTtl;
            return _inner.ReverseAsync(request, ct);
        })!;
    }
}
