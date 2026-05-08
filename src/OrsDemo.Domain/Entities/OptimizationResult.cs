using OrsDemo.Domain.Common;

namespace OrsDemo.Domain.Entities;

public class OptimizationStep
{
    public string Type { get; init; } = string.Empty;
    public long? JobId { get; init; }
    public long? ShipmentId { get; init; }
    public long Arrival { get; init; }
    public long Duration { get; init; }
    public IReadOnlyList<long> Load { get; init; } = [];
    public double[]? Location { get; init; }
}

public class OptimizedRoute : Entity<int>
{
    public int VehicleId { get; private set; }
    public long Cost { get; private set; }
    public long Duration { get; private set; }
    public long Distance { get; private set; }
    public long WaitingTime { get; private set; }
    public long ServiceTime { get; private set; }
    public IReadOnlyList<OptimizationStep> Steps { get; private set; } = [];
    public IReadOnlyList<int> Delivery { get; private set; } = [];
    public IReadOnlyList<int> Pickup { get; private set; } = [];

    private OptimizedRoute() { }

    public static OptimizedRoute Create(
        int vehicleId, long cost, long duration, long distance,
        long waitingTime, long serviceTime,
        IReadOnlyList<OptimizationStep> steps,
        IReadOnlyList<int> delivery,
        IReadOnlyList<int> pickup)
        => new()
        {
            Id = vehicleId,
            VehicleId = vehicleId,
            Cost = cost,
            Duration = duration,
            Distance = distance,
            WaitingTime = waitingTime,
            ServiceTime = serviceTime,
            Steps = steps,
            Delivery = delivery,
            Pickup = pickup
        };
}

public class OptimizationResult : Entity<Guid>
{
    public long TotalCost { get; private set; }
    public long TotalDuration { get; private set; }
    public long TotalDistance { get; private set; }
    public int UnassignedCount { get; private set; }
    public IReadOnlyList<OptimizedRoute> Routes { get; private set; } = [];

    private OptimizationResult() { }

    public static OptimizationResult Create(
        long totalCost, long totalDuration, long totalDistance,
        int unassignedCount, IReadOnlyList<OptimizedRoute> routes)
        => new()
        {
            Id = Guid.NewGuid(),
            TotalCost = totalCost,
            TotalDuration = totalDuration,
            TotalDistance = totalDistance,
            UnassignedCount = unassignedCount,
            Routes = routes
        };
}
