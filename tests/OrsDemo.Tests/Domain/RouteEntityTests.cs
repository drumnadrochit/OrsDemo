using FluentAssertions;
using OrsDemo.Domain.Entities;

namespace OrsDemo.Tests.Domain;

public class RouteEntityTests
{
    [Fact]
    public void Create_SetsAllProperties()
    {
        var summary  = new RouteSummary { Distance = 1234.5, Duration = 300 };
        var segments = new List<RouteSegment>
        {
            new() { Distance = 1234.5, Duration = 300, Steps = [] }
        };
        List<double[]> geometry = [[16.37, 48.20], [16.38, 48.21]];
        var bbox     = new double[] { 16.37, 48.20, 16.38, 48.21 };

        var route = Route.Create(summary, segments, geometry, bbox, [], "driving-car");

        route.Id.Should().NotBe(Guid.Empty);
        route.Summary.Distance.Should().Be(1234.5);
        route.Summary.Duration.Should().Be(300);
        route.Segments.Should().HaveCount(1);
        route.Geometry.Should().HaveCount(2);
        route.BoundingBox.Should().Equal(bbox);
        route.WayPoints.Should().BeEmpty();
        route.Profile.Should().Be("driving-car");
    }

    [Fact]
    public void Create_TwoCalls_ProduceDifferentIds()
    {
        var summary  = new RouteSummary { Distance = 0, Duration = 0 };
        var route1 = Route.Create(summary, [], [], [], [], "foot-walking");
        var route2 = Route.Create(summary, [], [], [], [], "foot-walking");

        route1.Id.Should().NotBe(route2.Id);
    }
}
