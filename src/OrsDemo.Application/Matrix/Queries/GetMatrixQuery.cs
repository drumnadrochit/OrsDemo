using FluentValidation;
using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Application.Matrix.Queries;

public sealed record GetMatrixQuery(
    IReadOnlyList<double[]> Locations,
    string Profile,
    IReadOnlyList<int>? Sources = null,
    IReadOnlyList<int>? Destinations = null,
    IReadOnlyList<string>? Metrics = null,
    string Units = "m") : IRequest<MatrixResult>;

public sealed class GetMatrixQueryValidator : AbstractValidator<GetMatrixQuery>
{
    public GetMatrixQueryValidator()
    {
        RuleFor(x => x.Locations).NotEmpty().Must(l => l.Count >= 2)
            .WithMessage("Matrix requires at least two locations.");
        RuleFor(x => x.Profile).NotEmpty()
            .Must(p => RouteProfile.All.Any(r => r.Value == p));
    }
}

public sealed class GetMatrixQueryHandler : IRequestHandler<GetMatrixQuery, MatrixResult>
{
    private readonly IMatrixRepository _repository;

    public GetMatrixQueryHandler(IMatrixRepository repository)
        => _repository = repository;

    public Task<MatrixResult> Handle(GetMatrixQuery request, CancellationToken cancellationToken)
    {
        var metrics = (request.Metrics ?? ["duration"])
            .Select(m => m.Equals("distance", StringComparison.OrdinalIgnoreCase)
                ? MatrixMetric.Distance : MatrixMetric.Duration)
            .ToList();

        var domainRequest = new MatrixRequest
        {
            Locations = request.Locations.Select(c => Coordinate.Create(c[0], c[1])).ToList(),
            Profile = RouteProfile.From(request.Profile),
            Sources = request.Sources,
            Destinations = request.Destinations,
            Metrics = metrics,
            Units = request.Units
        };

        return _repository.GetMatrixAsync(domainRequest, cancellationToken);
    }
}
