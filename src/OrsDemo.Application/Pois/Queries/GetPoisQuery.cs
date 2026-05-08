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
    private static readonly int[] ValidCategoryGroupIds = [100, 120, 130, 150, 160, 190, 200, 220, 260, 330, 360, 390, 420, 560, 580, 620];

    public GetPoisQueryValidator()
    {
        RuleFor(x => x.GeoJson).NotEmpty();
        RuleFor(x => x.Buffer).GreaterThan(0);
        RuleFor(x => x.RequestType).NotEmpty()
            .Must(t => t is "pois" or "stats" or "list")
            .WithMessage("RequestType must be 'pois', 'stats', or 'list'.");
        RuleFor(x => x.CategoryGroupIds)
            .Must(ids => ids == null || ids.Count <= 5)
            .WithMessage("A maximum of 5 category_group_ids are allowed.")
            .Must(ids => ids == null || ids.All(id => ValidCategoryGroupIds.Contains(id)))
            .WithMessage($"category_group_ids must be one of: {string.Join(", ", ValidCategoryGroupIds)}.");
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
