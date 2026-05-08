using FluentAssertions;
using OrsDemo.Domain.Exceptions;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Tests.Domain;

public class CoordinateTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(16.3738, 48.2082)]   // Vienna
    [InlineData(-180, -90)]
    [InlineData(180, 90)]
    [InlineData(-73.9857, 40.7484)]  // New York
    public void Create_ValidCoordinate_ReturnsInstance(double lon, double lat)
    {
        var coord = Coordinate.Create(lon, lat);

        coord.Longitude.Should().Be(lon);
        coord.Latitude.Should().Be(lat);
    }

    [Theory]
    [InlineData(181, 0)]
    [InlineData(-181, 0)]
    [InlineData(0, 91)]
    [InlineData(0, -91)]
    [InlineData(200, 200)]
    public void Create_InvalidCoordinate_ThrowsInvalidCoordinateException(double lon, double lat)
    {
        var act = () => Coordinate.Create(lon, lat);

        act.Should().Throw<InvalidCoordinateException>();
    }

    [Fact]
    public void ToArray_ReturnsLonLatOrder()
    {
        var coord = Coordinate.Create(16.37, 48.20);

        var arr = coord.ToArray();

        arr.Should().HaveCount(2);
        arr[0].Should().Be(16.37);
        arr[1].Should().Be(48.20);
    }

    [Fact]
    public void Equals_SameValues_ReturnsTrue()
    {
        var a = Coordinate.Create(10, 20);
        var b = Coordinate.Create(10, 20);

        a.Should().Be(b);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentValues_ReturnsFalse()
    {
        var a = Coordinate.Create(10, 20);
        var b = Coordinate.Create(11, 20);

        a.Should().NotBe(b);
    }

    [Fact]
    public void ToString_FormatsLonLat()
    {
        var coord = Coordinate.Create(16.37, 48.20);

        var str = coord.ToString();

        str.Should().StartWith("[");
        str.Should().EndWith("]");
        str.Should().Contain(16.37.ToString()); // respects system locale
        str.Should().Contain(48.20.ToString());
    }
}
