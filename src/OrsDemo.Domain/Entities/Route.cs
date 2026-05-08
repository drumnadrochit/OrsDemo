using OrsDemo.Domain.Common;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Entities;

public class RouteSegmentStep
{
    public double Distance { get; init; }
    public double Duration { get; init; }
    public int Type { get; init; }
    public string Instruction { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int[] WayPoints { get; init; } = [];
}

public class RouteSegment
{
    public double Distance { get; init; }
    public double Duration { get; init; }
    public IReadOnlyList<RouteSegmentStep> Steps { get; init; } = [];
}

public class RouteSummary
{
    public double Distance { get; init; }  // metres
    public double Duration { get; init; }  // seconds
    public double? Ascent { get; init; }   // metres
    public double? Descent { get; init; }  // metres
}

/// <summary>
/// Domain entity representing a computed route.
/// </summary>
public class Route : Entity<Guid>
{
    public RouteSummary Summary { get; private set; } = null!;
    public IReadOnlyList<RouteSegment> Segments { get; private set; } = [];
    public IReadOnlyList<double[]> Geometry { get; private set; } = [];
    public double[] BoundingBox { get; private set; } = [];
    public int[] WayPoints { get; private set; } = [];
    public string Profile { get; private set; } = string.Empty;

    private Route() { }

    public static Route Create(
        RouteSummary summary,
        IReadOnlyList<RouteSegment> segments,
        IReadOnlyList<double[]> geometry,
        double[] boundingBox,
        int[] wayPoints,
        string profile)
    {
        return new Route
        {
            Id = Guid.NewGuid(),
            Summary = summary,
            Segments = segments,
            Geometry = geometry,
            BoundingBox = boundingBox,
            WayPoints = wayPoints,
            Profile = profile
        };
    }
}
