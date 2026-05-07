using FluentValidation;
using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.Interfaces;

namespace OrsDemo.Application.Pois.Queries;

public sealed record GetPoisQuery(
    string RequestType,
    string GeoJson,
    double Buffer,
    IReadOnlyList<int>? CategoryGroupIds = null,
    IReadOnlyList<int>? CategoryIds = null,
    int Limit = 200,
    bool SortByDistance = false) : IRequest<IReadOnlyList<Poi>>;

public sealed class GetPoisQueryValidator : AbstractValidator<GetPoisQuery>
{
    public GetPoisQueryValidator()
    {
        RuleFor(x => x.GeoJson).NotEmpty();
        RuleFor(x => x.Buffer).GreaterThan(0);
        RuleFor(x => x.RequestType).NotEmpty()
            .Must(t => t is "pois" or "stats" or "list")
            .WithMessage("RequestType must be 'pois', 'stats', or 'list'.");
    }
}

public sealed class GetPoisQueryHandler : IRequestHandler<GetPoisQuery, IReadOnlyList<Poi>>
{
    private readonly IPoiRepository _repository;

    public GetPoisQueryHandler(IPoiRepository repository)
        => _repository = repository;

    public Task<IReadOnlyList<Poi>> Handle(GetPoisQuery request, CancellationToken cancellationToken)
    {
        var reqType = request.RequestType.ToLowerInvariant() switch
        {
            "stats" => PoiRequestType.Stats,
            "list"  => PoiRequestType.List,
            _       => PoiRequestType.Pois
        };

        var domainRequest = new PoiRequest
        {
            RequestType = reqType,
            Geometry = new PoiGeometry { GeoJson = request.GeoJson, Buffer = request.Buffer },
            CategoryGroupIds = request.CategoryGroupIds,
            CategoryIds = request.CategoryIds,
            Limit = request.Limit,
            SortByDistance = request.SortByDistance
        };

        return _repository.GetPoisAsync(domainRequest, cancellationToken);
    }
}
