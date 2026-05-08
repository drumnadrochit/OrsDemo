using FluentAssertions;
using OrsDemo.Domain.ValueObjects;

namespace OrsDemo.Tests.Domain;

public class BoundingBoxTests
{
    [Fact]
    public void Constructor_StoresValues()
    {
        var bb = new BoundingBox(10, 20, 30, 40);

        bb.MinLongitude.Should().Be(10);
        bb.MinLatitude.Should().Be(20);
        bb.MaxLongitude.Should().Be(30);
        bb.MaxLatitude.Should().Be(40);
    }

    [Fact]
    public void ToArray_ReturnsCorrectOrder()
    {
        var bb = new BoundingBox(1, 2, 3, 4);

        var arr = bb.ToArray();

        arr.Should().Equal(1, 2, 3, 4);
    }

    [Fact]
    public void Equals_SameValues_ReturnsTrue()
    {
        var a = new BoundingBox(1, 2, 3, 4);
        var b = new BoundingBox(1, 2, 3, 4);

        a.Should().Be(b);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentValues_ReturnsFalse()
    {
        var a = new BoundingBox(1, 2, 3, 4);
        var b = new BoundingBox(1, 2, 3, 5);

        a.Should().NotBe(b);
    }
}
