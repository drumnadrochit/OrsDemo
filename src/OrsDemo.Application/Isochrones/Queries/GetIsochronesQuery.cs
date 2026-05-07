using FluentValidation;
using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Application.Isochrones.Queries;

public sealed record GetIsochronesQuery(
    IReadOnlyList<double[]> Locations,
    string Profile,
    IReadOnlyList<double> Range,
    string RangeType = "time",
    double? Interval = null,
    bool Smoothing = true) : IRequest<Isochrone>;

public sealed class GetIsochronesQueryValidator : AbstractValidator<GetIsochronesQuery>
{
    public GetIsochronesQueryValidator()
    {
        RuleFor(x => x.Locations).NotEmpty().Must(l => l.Count >= 1);
        RuleFor(x => x.Range).NotEmpty();
        RuleFor(x => x.RangeType).Must(r => r is "time" or "distance")
            .WithMessage("RangeType must be 'time' or 'distance'.");
        RuleFor(x => x.Profile).NotEmpty()
            .Must(p => RouteProfile.All.Any(r => r.Value == p));
    }
}

public sealed class GetIsochronesQueryHandler : IRequestHandler<GetIsochronesQuery, Isochrone>
{
    private readonly IIsochroneRepository _repository;

    public GetIsochronesQueryHandler(IIsochroneRepository repository)
        => _repository = repository;

    public Task<Isochrone> Handle(GetIsochronesQuery request, CancellationToken cancellationToken)
    {
        var rangeType = request.RangeType.Equals("distance", StringComparison.OrdinalIgnoreCase)
            ? IsochroneRangeType.Distance
            : IsochroneRangeType.Time;

        var domainRequest = new IsochroneRequest
        {
            Locations = request.Locations.Select(c => Coordinate.Create(c[0], c[1])).ToList(),
            Profile = RouteProfile.From(request.Profile),
            Range = request.Range,
            RangeType = rangeType,
            Interval = request.Interval,
            Smoothing = request.Smoothing
        };

        return _repository.GetIsochronesAsync(domainRequest, cancellationToken);
    }
}
