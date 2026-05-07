using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class MatrixRepository : IMatrixRepository
{
    private readonly OrsHttpClient _client;

    public MatrixRepository(OrsHttpClient client) => _client = client;

    public async Task<MatrixResult> GetMatrixAsync(
        MatrixRequest request, CancellationToken ct = default)
    {
        var body = new
        {
            locations = request.Locations.Select(c => c.ToArray()).ToList(),
            sources = request.Sources?.ToList(),
            destinations = request.Destinations?.ToList(),
            metrics = request.Metrics.Select(m => m.ToString().ToLower()).ToList(),
            units = request.Units
        };

        var url = $"/v2/matrix/{request.Profile.Value}";
        var response = await _client.PostAsync<OrsMatrixResponse>(url, body, ct);

        var durations = (response.Durations ?? [])
            .Select(row => (IReadOnlyList<double?>)row.AsReadOnly())
            .ToList();

        var distances = (response.Distances ?? [])
            .Select(row => (IReadOnlyList<double?>)row.AsReadOnly())
            .ToList();

        var sources = response.Sources?.Select(w => w.Location ?? []).ToList() ?? [];
        var destinations = response.Destinations?.Select(w => w.Location ?? []).ToList() ?? [];

        return MatrixResult.Create(request.Profile.Value, durations, distances, sources, destinations);
    }
}
