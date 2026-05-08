using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Infrastructure.Http;
using OrsDemo.Infrastructure.Models;

namespace OrsDemo.Infrastructure.Repositories;

public sealed class OptimizationRepository : IOptimizationRepository
{
    private readonly OrsHttpClient _client;

    public OptimizationRepository(OrsHttpClient client) => _client = client;

    public async Task<OptimizationResult> OptimizeAsync(
        OptimizationRequest request, CancellationToken ct = default)
    {
        // Build Vroom-compatible request body
        var body = new
        {
            vehicles = request.Vehicles.Select(v => new
            {
                id = v.Id,
                start = v.Start,
                end = v.End,
                capacity = v.Capacity.Count > 0 ? v.Capacity : null,
                skills = v.Skills.Count > 0 ? v.Skills : null,
                time_window = v.TimeWindow
            }),
            jobs = request.Jobs.Select(j => new
            {
                id = j.Id,
                location = j.Location,
                delivery = j.Delivery.Count > 0 ? j.Delivery : null,
                pickup = j.Pickup.Count > 0 ? j.Pickup : null,
                skills = j.Skills.Count > 0 ? j.Skills : null,
                service = j.Service > 0 ? j.Service : (int?)null,
                time_windows = j.TimeWindows.Count > 0 ? j.TimeWindows : null,
                priority = j.Priority
            }),
            shipments = request.Shipments.Select(s => new
            {
                pickup = new
                {
                    id = s.Pickup.Id,
                    location = s.Pickup.Location,
                    service = s.Pickup.Service > 0 ? s.Pickup.Service : (int?)null,
                    time_windows = s.Pickup.TimeWindows.Count > 0 ? s.Pickup.TimeWindows : null
                },
                delivery = new
                {
                    id = s.Delivery.Id,
                    location = s.Delivery.Location,
                    service = s.Delivery.Service > 0 ? s.Delivery.Service : (int?)null,
                    time_windows = s.Delivery.TimeWindows.Count > 0 ? s.Delivery.TimeWindows : null
                },
                amount = s.Amount.Count > 0 ? s.Amount : null,
                skills = s.Skills.Count > 0 ? s.Skills : null,
                priority = s.Priority
            })
        };

        var response = await _client.PostAsync<OrsOptimizationResponse>("/optimization", body, ct);

        var routes = response.Routes?.Select(r => OptimizedRoute.Create(
            r.Vehicle, r.Cost, r.Duration, r.Distance, r.WaitingTime, r.ServiceTime,
            r.Steps?.Select(s => new OptimizationStep
            {
                Type = s.Type ?? string.Empty,
                JobId = s.Job,
                ShipmentId = s.Shipment,
                Arrival = s.Arrival,
                Duration = s.Duration,
                Load = (IReadOnlyList<long>?)s.Load ?? [],
                Location = s.Location
            }).ToList() ?? [],
            r.Delivery ?? [],
            r.Pickup ?? [])
        ).ToList() ?? [];

        return OptimizationResult.Create(
            response.Summary?.Cost ?? 0,
            response.Summary?.Duration ?? 0,
            response.Summary?.Distance ?? 0,
            response.Unassigned?.Count ?? 0,
            routes);
    }
}
