using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class ExportRepository : IExportRepository
{
    private readonly OrsHttpClient _client;

    public ExportRepository(OrsHttpClient client) => _client = client;

    public async Task<ExportGraph> ExportGraphAsync(
        ExportRequest request, CancellationToken ct = default)
    {
        var body = new
        {
            bbox = request.BoundingBox.ToArray()
        };

        var suffix = request.Format == ExportFormat.TopoJson ? "/topojson" : "/json";
        var url = $"/v2/export/{request.Profile.Value}{suffix}";

        var response = await _client.PostAsync<OrsExportResponse>(url, body, ct);

        var nodes = response.Nodes?.Select(n => new GraphNode
        {
            NodeId = n.NodeId,
            Longitude = n.Location?.Length > 0 ? n.Location[0] : 0,
            Latitude = n.Location?.Length > 1 ? n.Location[1] : 0
        }).ToList() ?? [];

        var edges = response.Edges?.Select(e => new GraphEdge
        {
            FromId = e.FromId,
            ToId = e.ToId,
            Weight = e.Weight,
            Bothways = e.Bothways
        }).ToList() ?? [];

        return ExportGraph.Create(request.Profile.Value, nodes, edges);
    }
}
