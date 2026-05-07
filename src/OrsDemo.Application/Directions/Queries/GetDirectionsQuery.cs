using FluentValidation;
using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Application.Directions.Queries;

// ── Query ──────────────────────────────────────────────────────────────────

/// <summary>Query record for the Directions service.</summary>
public sealed record GetDirectionsQuery(
    IReadOnlyList<double[]> Coordinates,
    string Profile = "driving-car",
    bool AlternativeRoutes = false,
    string Language = "en",
    bool Instructions = true,
    bool Geometry = true,
    string Units = "m") : IRequest<IReadOnlyList<Route>>;

// ── Validator ─────────────────────────────────────────────────────────────

public sealed class GetDirectionsQueryValidator : AbstractValidator<GetDirectionsQuery>
{
    public GetDirectionsQueryValidator()
    {
        RuleFor(x => x.Coordinates)
            .NotEmpty().WithMessage("At least two coordinates are required.")
            .Must(c => c.Count >= 2).WithMessage("Directions require at least two waypoints.");

        RuleFor(x => x.Profile)
            .NotEmpty()
            .Must(p => RouteProfile.All.Any(r => r.Value == p))
            .WithMessage(x => $"Unknown profile '{x.Profile}'. Supported: {string.Join(", ", RouteProfile.All)}");
    }
}

// ── Handler ───────────────────────────────────────────────────────────────

public sealed class GetDirectionsQueryHandler : IRequestHandler<GetDirectionsQuery, IReadOnlyList<Route>>
{
    private readonly IDirectionsRepository _repository;

    public GetDirectionsQueryHandler(IDirectionsRepository repository)
        => _repository = repository;

    public Task<IReadOnlyList<Route>> Handle(GetDirectionsQuery request, CancellationToken cancellationToken)
    {
        var domainRequest = new DirectionsRequest
        {
            Coordinates = request.Coordinates
                .Select(c => Coordinate.Create(c[0], c[1]))
                .ToList(),
            Profile = RouteProfile.From(request.Profile),
            AlternativeRoutes = request.AlternativeRoutes,
            Language = request.Language,
            Instructions = request.Instructions,
            Geometry = request.Geometry,
            Units = request.Units
        };

        return _repository.GetDirectionsAsync(domainRequest, cancellationToken);
    }
}
