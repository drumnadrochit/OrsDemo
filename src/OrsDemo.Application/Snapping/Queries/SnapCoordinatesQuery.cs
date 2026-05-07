using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Application.Snapping.Queries;

public sealed record SnapCoordinatesQuery(
    IReadOnlyList<double[]> Locations,
    string Profile,
    double Radius = 350) : IRequest<IReadOnlyList<SnappedPoint?>>;

public sealed class SnapCoordinatesQueryHandler : IRequestHandler<SnapCoordinatesQuery, IReadOnlyList<SnappedPoint?>>
{
    private readonly ISnappingRepository _repository;

    public SnapCoordinatesQueryHandler(ISnappingRepository repository)
        => _repository = repository;

    public Task<IReadOnlyList<SnappedPoint?>> Handle(SnapCoordinatesQuery request, CancellationToken cancellationToken)
    {
        var domainRequest = new SnappingRequest
        {
            Locations = request.Locations.Select(c => Coordinate.Create(c[0], c[1])).ToList(),
            Profile = RouteProfile.From(request.Profile),
            Radius = request.Radius
        };
        return _repository.SnapAsync(domainRequest, cancellationToken);
    }
}
