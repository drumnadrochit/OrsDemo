using OrsDemo.Domain.Common;

namespace OrsDemo.Domain.Entities;

public class GraphNode
{
    public int NodeId { get; init; }
    public double Longitude { get; init; }
    public double Latitude { get; init; }
}

public class GraphEdge
{
    public int FromId { get; init; }
    public int ToId { get; init; }
    public double Weight { get; init; }
    public bool Bothways { get; init; }
}

/// <summary>
/// Raw graph export result.
/// </summary>
public class ExportGraph : Entity<Guid>
{
    public IReadOnlyList<GraphNode> Nodes { get; private set; } = [];
    public IReadOnlyList<GraphEdge> Edges { get; private set; } = [];
    public string Profile { get; private set; } = string.Empty;

    private ExportGraph() { }

    public static ExportGraph Create(
        string profile,
        IReadOnlyList<GraphNode> nodes,
        IReadOnlyList<GraphEdge> edges)
        => new() { Id = Guid.NewGuid(), Profile = profile, Nodes = nodes, Edges = edges };
}
