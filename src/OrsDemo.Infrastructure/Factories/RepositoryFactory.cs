using Microsoft.Extensions.Caching.Memory;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Decorators;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Repositories;

namespace OrsDemo.Infrastructure.Factories;

/// <summary>
/// Factory that wires Decorator chains for each repository.
/// Pattern: Factory Method (refactoring.guru) — centralises construction of decorated objects.
/// </summary>
public static class RepositoryFactory
{
    public static IDirectionsRepository CreateDirectionsRepository(
        OrsHttpClient client, IMemoryCache cache)
        => new CachingDirectionsRepository(new DirectionsRepository(client), cache);

    public static IIsochroneRepository CreateIsochroneRepository(
        OrsHttpClient client, IMemoryCache cache)
        => new CachingIsochroneRepository(new IsochroneRepository(client), cache);

    public static IMatrixRepository CreateMatrixRepository(OrsHttpClient client)
        => new MatrixRepository(client);

    public static IPoiRepository CreatePoiRepository(OrsHttpClient client)
        => new PoiRepository(client);

    public static IElevationRepository CreateElevationRepository(OrsHttpClient client)
        => new ElevationRepository(client);

    public static IGeocodingRepository CreateGeocodingRepository(
        OrsHttpClient client, IMemoryCache cache)
        => new CachingGeocodingRepository(new GeocodingRepository(client), cache);

    public static IOptimizationRepository CreateOptimizationRepository(OrsHttpClient client)
        => new OptimizationRepository(client);

    public static ISnappingRepository CreateSnappingRepository(OrsHttpClient client)
        => new SnappingRepository(client);

    public static IExportRepository CreateExportRepository(OrsHttpClient client)
        => new ExportRepository(client);
}
