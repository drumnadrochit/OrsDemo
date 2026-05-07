using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Application.Geocoding.Queries;

// ── Search ────────────────────────────────────────────────────────────────

public sealed record GeocodeSearchQuery(
    string Text,
    int Size = 10,
    string Language = "en",
    double[]? FocusPoint = null,
    double[]? BoundaryRect = null) : IRequest<IReadOnlyList<GeocodingFeature>>;

public sealed class GeocodeSearchQueryHandler : IRequestHandler<GeocodeSearchQuery, IReadOnlyList<GeocodingFeature>>
{
    private readonly IGeocodingRepository _repository;

    public GeocodeSearchQueryHandler(IGeocodingRepository repository)
        => _repository = repository;

    public Task<IReadOnlyList<GeocodingFeature>> Handle(GeocodeSearchQuery request, CancellationToken cancellationToken)
    {
        var domainRequest = new GeocodeSearchRequest
        {
            Text = request.Text,
            Size = request.Size,
            Language = request.Language,
            FocusPoint = request.FocusPoint is not null
                ? Coordinate.Create(request.FocusPoint[0], request.FocusPoint[1])
                : null,
            BoundaryRect = request.BoundaryRect is { Length: 4 } br
                ? new BoundingBox(br[0], br[1], br[2], br[3])
                : null
        };
        return _repository.SearchAsync(domainRequest, cancellationToken);
    }
}

// ── Autocomplete ──────────────────────────────────────────────────────────

public sealed record GeocodeAutocompleteQuery(string Text) : IRequest<IReadOnlyList<GeocodingFeature>>;

public sealed class GeocodeAutocompleteQueryHandler
    : IRequestHandler<GeocodeAutocompleteQuery, IReadOnlyList<GeocodingFeature>>
{
    private readonly IGeocodingRepository _repository;

    public GeocodeAutocompleteQueryHandler(IGeocodingRepository repository)
        => _repository = repository;

    public Task<IReadOnlyList<GeocodingFeature>> Handle(GeocodeAutocompleteQuery request, CancellationToken cancellationToken)
        => _repository.AutocompleteAsync(request.Text, cancellationToken);
}

// ── Structured Search ─────────────────────────────────────────────────────

public sealed record GeocodeStructuredQuery(
    string? Address = null,
    string? Neighbourhood = null,
    string? Borough = null,
    string? Locality = null,
    string? County = null,
    string? Region = null,
    string? PostalCode = null,
    string? Country = null,
    int Size = 10) : IRequest<IReadOnlyList<GeocodingFeature>>;

public sealed class GeocodeStructuredQueryHandler
    : IRequestHandler<GeocodeStructuredQuery, IReadOnlyList<GeocodingFeature>>
{
    private readonly IGeocodingRepository _repository;

    public GeocodeStructuredQueryHandler(IGeocodingRepository repository)
        => _repository = repository;

    public Task<IReadOnlyList<GeocodingFeature>> Handle(GeocodeStructuredQuery request, CancellationToken cancellationToken)
    {
        var domainRequest = new GeocodeStructuredRequest
        {
            Address = request.Address,
            Neighbourhood = request.Neighbourhood,
            Borough = request.Borough,
            Locality = request.Locality,
            County = request.County,
            Region = request.Region,
            PostalCode = request.PostalCode,
            Country = request.Country,
            Size = request.Size
        };
        return _repository.StructuredSearchAsync(domainRequest, cancellationToken);
    }
}

// ── Reverse ───────────────────────────────────────────────────────────────

public sealed record GeocodeReverseQuery(
    double Longitude,
    double Latitude,
    int Size = 1,
    string Language = "en") : IRequest<IReadOnlyList<GeocodingFeature>>;

public sealed class GeocodeReverseQueryHandler
    : IRequestHandler<GeocodeReverseQuery, IReadOnlyList<GeocodingFeature>>
{
    private readonly IGeocodingRepository _repository;

    public GeocodeReverseQueryHandler(IGeocodingRepository repository)
        => _repository = repository;

    public Task<IReadOnlyList<GeocodingFeature>> Handle(GeocodeReverseQuery request, CancellationToken cancellationToken)
    {
        var domainRequest = new GeocodeReverseRequest
        {
            Point = Coordinate.Create(request.Longitude, request.Latitude),
            Size = request.Size,
            Language = request.Language
        };
        return _repository.ReverseAsync(domainRequest, cancellationToken);
    }
}
