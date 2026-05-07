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

    public Task<IReadOnlyList<Route>> GetDirectionsAsync(
        DirectionsRequest request, CancellationToken ct = default)
    {
        var key = $"directions:{request.Profile.Value}:{string.Join("|", request.Coordinates.Select(c => c.ToString()))}:{request.AlternativeRoutes}";

        return _cache.GetOrCreateAsync(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTtl;
            return _inner.GetDirectionsAsync(request, ct);
        })!;
    }
}
