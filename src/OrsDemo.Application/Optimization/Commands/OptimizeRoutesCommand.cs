using FluentValidation;
using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;

namespace OrsDemo.Application.Optimization.Commands;

// ── DTOs used in the command ───────────────────────────────────────────────

public record VehicleDto(
    int Id,
    double[] Start,
    double[]? End = null,
    int[]? Capacity = null,
    int[]? Skills = null,
    long[]? TimeWindow = null);

public record JobDto(
    long Id,
    double[] Location,
    int[]? Delivery = null,
    int[]? Pickup = null,
    int[]? Skills = null,
    int Service = 0,
    int Priority = 0);

public record ShipmentStepDto(long Id, double[] Location, int Service = 0);

public record ShipmentDto(
    ShipmentStepDto Pickup,
    ShipmentStepDto Delivery,
    int[]? Amount = null,
    int[]? Skills = null,
    int Priority = 0);

// ── Command ────────────────────────────────────────────────────────────────

public sealed record OptimizeRoutesCommand(
    IReadOnlyList<VehicleDto> Vehicles,
    IReadOnlyList<JobDto> Jobs,
    IReadOnlyList<ShipmentDto> Shipments,
    string? Profile = null) : IRequest<OptimizationResult>;

// ── Validator ─────────────────────────────────────────────────────────────

public sealed class OptimizeRoutesCommandValidator : AbstractValidator<OptimizeRoutesCommand>
{
    public OptimizeRoutesCommandValidator()
    {
        RuleFor(x => x.Vehicles).NotEmpty().WithMessage("At least one vehicle is required.");
        RuleFor(x => x).Must(x => x.Jobs.Any() || x.Shipments.Any())
            .WithMessage("At least one job or shipment is required.");
    }
}

// ── Handler ───────────────────────────────────────────────────────────────

public sealed class OptimizeRoutesCommandHandler : IRequestHandler<OptimizeRoutesCommand, OptimizationResult>
{
    private readonly IOptimizationRepository _repository;

    public OptimizeRoutesCommandHandler(IOptimizationRepository repository)
        => _repository = repository;

    public Task<OptimizationResult> Handle(OptimizeRoutesCommand request, CancellationToken cancellationToken)
    {
        var domainRequest = new OptimizationRequest
        {
            Profile = request.Profile,
            Vehicles = request.Vehicles.Select(v => new OptimizationVehicle
            {
                Id = v.Id,
                Start = v.Start,
                End = v.End,
                Capacity = v.Capacity ?? [],
                Skills = v.Skills ?? [],
                TimeWindow = v.TimeWindow
            }).ToList(),
            Jobs = request.Jobs.Select(j => new OptimizationJob
            {
                Id = j.Id,
                Location = j.Location,
                Delivery = j.Delivery ?? [],
                Pickup = j.Pickup ?? [],
                Skills = j.Skills ?? [],
                Service = j.Service,
                Priority = j.Priority
            }).ToList(),
            Shipments = request.Shipments.Select(s => new OptimizationShipment
            {
                Amount = s.Amount ?? [],
                Skills = s.Skills ?? [],
                Priority = s.Priority,
                Pickup = new OptimizationShipmentStep
                {
                    Id = s.Pickup.Id,
                    Location = s.Pickup.Location,
                    Service = s.Pickup.Service
                },
                Delivery = new OptimizationShipmentStep
                {
                    Id = s.Delivery.Id,
                    Location = s.Delivery.Location,
                    Service = s.Delivery.Service
                }
            }).ToList()
        };

        return _repository.OptimizeAsync(domainRequest, cancellationToken);
    }
}
