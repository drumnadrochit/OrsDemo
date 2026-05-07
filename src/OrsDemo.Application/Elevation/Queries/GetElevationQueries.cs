using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Application.Elevation.Queries;

public sealed record GetElevationPointQuery(double Longitude, double Latitude) : IRequest<ElevationPoint>;

public sealed class GetElevationPointQueryHandler : IRequestHandler<GetElevationPointQuery, ElevationPoint>
{
    private readonly IElevationRepository _repository;

    public GetElevationPointQueryHandler(IElevationRepository repository)
        => _repository = repository;

    public Task<ElevationPoint> Handle(GetElevationPointQuery request, CancellationToken cancellationToken)
    {
        var domainRequest = new ElevationPointRequest
        {
            Point = Coordinate.Create(request.Longitude, request.Latitude)
        };
        return _repository.GetElevationPointAsync(domainRequest, cancellationToken);
    }
}

public sealed record GetElevationLineQuery(
    IReadOnlyList<double[]> Geometry) : IRequest<ElevationLineResult>;

public sealed class GetElevationLineQueryHandler : IRequestHandler<GetElevationLineQuery, ElevationLineResult>
{
    private readonly IElevationRepository _repository;

    public GetElevationLineQueryHandler(IElevationRepository repository)
        => _repository = repository;

    public Task<ElevationLineResult> Handle(GetElevationLineQuery request, CancellationToken cancellationToken)
    {
        var domainRequest = new ElevationLineRequest
        {
            Geometry = request.Geometry.Select(c => Coordinate.Create(c[0], c[1])).ToList()
        };
        return _repository.GetElevationLineAsync(domainRequest, cancellationToken);
    }
}
