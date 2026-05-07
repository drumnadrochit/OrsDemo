using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Enums;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Domain.Interfaces;

public class ExportRequest
{
    public required BoundingBox BoundingBox { get; init; }
    public required RouteProfile Profile { get; init; }
    public ExportFormat Format { get; init; } = ExportFormat.Json;
}

public interface IExportRepository
{
    Task<ExportGraph> ExportGraphAsync(ExportRequest request, CancellationToken ct = default);
}
