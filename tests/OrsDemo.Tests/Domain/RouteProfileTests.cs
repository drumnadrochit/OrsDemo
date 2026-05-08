using FluentAssertions;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Tests.Domain;

public class RouteProfileTests
{
    [Theory]
    [InlineData("driving-car")]
    [InlineData("driving-hgv")]
    [InlineData("cycling-regular")]
    [InlineData("cycling-road")]
    [InlineData("cycling-mountain")]
    [InlineData("cycling-electric")]
    [InlineData("foot-walking")]
    [InlineData("foot-hiking")]
    [InlineData("wheelchair")]
    public void From_KnownProfile_ReturnsProfile(string value)
    {
        var profile = RouteProfile.From(value);

        profile.Value.Should().Be(value);
    }

    [Theory]
    [InlineData("DRIVING-CAR")]
    [InlineData("Foot-Walking")]
    [InlineData("WHEELCHAIR")]
    public void From_CaseInsensitive_ReturnsProfile(string value)
    {
        var act = () => RouteProfile.From(value);

        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("bus")]
    [InlineData("")]
    [InlineData("unknown-profile")]
    public void From_UnknownProfile_ThrowsArgumentException(string value)
    {
        var act = () => RouteProfile.From(value);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void All_ContainsNineProfiles()
    {
        RouteProfile.All.Should().HaveCount(9);
    }

    [Fact]
    public void Equals_SameProfile_ReturnsTrue()
    {
        var a = RouteProfile.From("driving-car");
        var b = RouteProfile.DrivingCar;

        a.Should().Be(b);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        RouteProfile.DrivingCar.ToString().Should().Be("driving-car");
    }
}
