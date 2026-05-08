using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using OrsDemo.Domain.Entities;
using OrsDemo.Domain.Interfaces;
using OrsDemo.Domain.ValueObjects;
using OrsDemo.Application.Directions.Queries;
using OrsDemo.Application.Elevation.Queries;

namespace OrsDemo.Tests.Application;

/// <summary>
/// Tests that query handlers correctly map their input to domain requests
/// and delegate to the appropriate repository.
/// </summary>
public class QueryHandlerTests
{
    // ── Directions ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetDirectionsHandler_CallsRepository_WithMappedRequest()
    {
        var repo  = Substitute.For<IDirectionsRepository>();
        var route = Route.Create(new RouteSummary { Distance = 100, Duration = 60 }, [], [], [], [], "driving-car");
        repo.GetDirectionsAsync(Arg.Any<DirectionsRequest>(), Arg.Any<CancellationToken>())
            .Returns(new List<Route> { route });

        var handler = new GetDirectionsQueryHandler(repo);
        var query   = new GetDirectionsQuery(
            Coordinates: [[16.37, 48.20], [16.38, 48.21]],
            Profile: "driving-car");

        var result = await handler.Handle(query, CancellationToken.None);

        result.Should().ContainSingle();
        await repo.Received(1).GetDirectionsAsync(
            Arg.Is<DirectionsRequest>(r =>
                r.Profile == RouteProfile.DrivingCar &&
                r.Coordinates.Count == 2),
            Arg.Any<CancellationToken>());
    }

    // ── Elevation point ─────────────────────────────────────────────────────

    [Fact]
    public async Task GetElevationPointHandler_CallsRepository()
    {
        var repo  = Substitute.For<IElevationRepository>();
        var point = ElevationPoint.Create(16.37, 48.20, 173.5);
        repo.GetElevationPointAsync(Arg.Any<ElevationPointRequest>(), Arg.Any<CancellationToken>())
            .Returns(point);

        var handler = new GetElevationPointQueryHandler(repo);
        var query   = new GetElevationPointQuery(16.37, 48.20);

        var result = await handler.Handle(query, CancellationToken.None);

        result.Elevation.Should().Be(173.5);
        await repo.Received(1).GetElevationPointAsync(
            Arg.Is<ElevationPointRequest>(r =>
                r.Point.Longitude == 16.37 && r.Point.Latitude == 48.20),
            Arg.Any<CancellationToken>());
    }

    // ── Elevation line ──────────────────────────────────────────────────────

    [Fact]
    public async Task GetElevationLineHandler_MapsCoordinatesAndCallsRepository()
    {
        var repo   = Substitute.For<IElevationRepository>();
        List<double[]> coords = [[16.37, 48.20, 170], [16.38, 48.21, 175]];
        var result_entity = ElevationLineResult.Create(coords);
        repo.GetElevationLineAsync(Arg.Any<ElevationLineRequest>(), Arg.Any<CancellationToken>())
            .Returns(result_entity);

        var handler = new GetElevationLineQueryHandler(repo);
        var query   = new GetElevationLineQuery([[16.37, 48.20], [16.38, 48.21]]);

        var result = await handler.Handle(query, CancellationToken.None);

        result.Coordinates.Should().HaveCount(2);
        await repo.Received(1).GetElevationLineAsync(
            Arg.Is<ElevationLineRequest>(r => r.Geometry.Count == 2),
            Arg.Any<CancellationToken>());
    }
}
