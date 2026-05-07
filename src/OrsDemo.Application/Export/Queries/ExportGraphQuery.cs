using MediatR;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Application.Export.Queries;

public sealed record ExportGraphQuery(
    double MinLon, double MinLat,
    double MaxLon, double MaxLat,
    string Profile,
    string Format = "json") : IRequest<ExportGraph>;

public sealed class ExportGraphQueryHandler : IRequestHandler<ExportGraphQuery, ExportGraph>
{
    private readonly IExportRepository _repository;

    public ExportGraphQueryHandler(IExportRepository repository)
        => _repository = repository;

    public Task<ExportGraph> Handle(ExportGraphQuery request, CancellationToken cancellationToken)
    {
        var domainRequest = new ExportRequest
        {
            BoundingBox = new BoundingBox(request.MinLon, request.MinLat, request.MaxLon, request.MaxLat),
            Profile = RouteProfile.From(request.Profile),
            Format = request.Format.Equals("topojson", StringComparison.OrdinalIgnoreCase)
                ? OrsDemo.Domain.Enums.ExportFormat.TopoJson
                : OrsDemo.Domain.Enums.ExportFormat.Json
        };
        return _repository.ExportGraphAsync(domainRequest, cancellationToken);
    }
}
