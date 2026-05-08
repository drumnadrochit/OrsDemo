using Microsoft.Extensions.Caching.Memory;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;

namespace OrsDemo.Infrastructure.Decorators;

/// <summary>
/// Caching decorator for IDirectionsRepository.
/// Pattern: Decorator (refactoring.guru) — wraps the real repository transparently.
/// </summary>
public sealed class CachingDirectionsRepository : IDirectionsRepository
{
    private readonly IDirectionsRepository _inner;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    public CachingDirectionsRepository(IDirectionsRepository inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<IReadOnlyList<Route>> GetDirectionsAsync(
        DirectionsRequest request, CancellationToken ct = default)
    {
        var key = $"directions:{request.Profile.Value}:{string.Join("|", request.Coordinates.Select(c => c.ToString()))}:{request.AlternativeRoutes}";

        if (_cache.TryGetValue(key, out IReadOnlyList<Route>? cached))
            return cached!;

        var result = await _inner.GetDirectionsAsync(request, ct);

        _cache.Set(key, result, CacheTtl);
        return result;
    }
}
