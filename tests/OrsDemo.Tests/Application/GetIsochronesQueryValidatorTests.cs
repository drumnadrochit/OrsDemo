using FluentAssertions;
using FluentValidation.TestHelper;
using OrsDemo.Application.Isochrones.Queries;

namespace OrsDemo.Tests.Application;

public class GetIsochronesQueryValidatorTests
{
    private readonly GetIsochronesQueryValidator _sut = new();

    [Fact]
    public void Valid_Query_PassesValidation()
    {
        var query = new GetIsochronesQuery(
            Locations: [[16.37, 48.20]],
            Profile: "driving-car",
            Range: [300, 600, 900],
            RangeType: "time");

        var result = _sut.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Valid_DistanceRangeType_PassesValidation()
    {
        var query = new GetIsochronesQuery(
            Locations: [[16.37, 48.20]],
            Profile: "foot-walking",
            Range: [500, 1000],
            RangeType: "distance");

        var result = _sut.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_EmptyLocations_FailsValidation()
    {
        var query = new GetIsochronesQuery(
            Locations: [],
            Profile: "driving-car",
            Range: [300]);

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Locations);
    }

    [Fact]
    public void Invalid_EmptyRange_FailsValidation()
    {
        var query = new GetIsochronesQuery(
            Locations: [[16.37, 48.20]],
            Profile: "driving-car",
            Range: []);

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Range);
    }

    [Fact]
    public void Invalid_BadRangeType_FailsValidation()
    {
        var query = new GetIsochronesQuery(
            Locations: [[16.37, 48.20]],
            Profile: "driving-car",
            Range: [300],
            RangeType: "speed");

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.RangeType);
    }

    [Fact]
    public void Invalid_UnknownProfile_FailsValidation()
    {
        var query = new GetIsochronesQuery(
            Locations: [[16.37, 48.20]],
            Profile: "flying-car",
            Range: [300]);

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Profile);
    }
}
