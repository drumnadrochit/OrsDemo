using OrsDemo.Domain.Entities;

namespace OrsDemo.Domain.Interfaces;

// ── Optimization domain request model ─────────────────────────────────────

public class OptimizationVehicle
{
    public required int Id { get; init; }
    public required double[] Start { get; init; }
    public double[]? End { get; init; }
    public IReadOnlyList<int> Capacity { get; init; } = [];
    public IReadOnlyList<int> Skills { get; init; } = [];
    public long[]? TimeWindow { get; init; }
    public int MaxTasks { get; init; } = int.MaxValue;
}

public class OptimizationJob
{
    public required long Id { get; init; }
    public required double[] Location { get; init; }
    public IReadOnlyList<int> Delivery { get; init; } = [];
    public IReadOnlyList<int> Pickup { get; init; } = [];
    public IReadOnlyList<int> Skills { get; init; } = [];
    public int Service { get; init; }
    public IReadOnlyList<long[]> TimeWindows { get; init; } = [];
    public int Priority { get; init; }
}

public class OptimizationShipment
{
    public required OptimizationShipmentStep Pickup { get; init; }
    public required OptimizationShipmentStep Delivery { get; init; }
    public IReadOnlyList<int> Amount { get; init; } = [];
    public IReadOnlyList<int> Skills { get; init; } = [];
    public int Priority { get; init; }
}

public class OptimizationShipmentStep
{
    public required long Id { get; init; }
    public required double[] Location { get; init; }
    public int Service { get; init; }
    public IReadOnlyList<long[]> TimeWindows { get; init; } = [];
}

public class OptimizationRequest
{
    public required IReadOnlyList<OptimizationVehicle> Vehicles { get; init; }
    public IReadOnlyList<OptimizationJob> Jobs { get; init; } = [];
    public IReadOnlyList<OptimizationShipment> Shipments { get; init; } = [];
    public string? Profile { get; init; }
}

public interface IOptimizationRepository
{
    Task<OptimizationResult> OptimizeAsync(OptimizationRequest request, CancellationToken ct = default);
}
