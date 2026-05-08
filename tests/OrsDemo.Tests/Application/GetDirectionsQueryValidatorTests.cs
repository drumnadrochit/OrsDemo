using FluentAssertions;
using FluentValidation.TestHelper;
using OrsDemo.Application.Directions.Queries;

namespace OrsDemo.Tests.Application;

public class GetDirectionsQueryValidatorTests
{
    private readonly GetDirectionsQueryValidator _sut = new();

    [Fact]
    public void Valid_TwoCoordinates_KnownProfile_PassesValidation()
    {
        var query = new GetDirectionsQuery(
            Coordinates: [[16.37, 48.20], [16.38, 48.21]],
            Profile: "driving-car");

        var result = _sut.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_EmptyCoordinates_FailsValidation()
    {
        var query = new GetDirectionsQuery(Coordinates: [], Profile: "driving-car");

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Coordinates);
    }

    [Fact]
    public void Invalid_OneCoordinate_FailsValidation()
    {
        var query = new GetDirectionsQuery(
            Coordinates: [[16.37, 48.20]],
            Profile: "driving-car");

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Coordinates);
    }

    [Fact]
    public void Invalid_UnknownProfile_FailsValidation()
    {
        var query = new GetDirectionsQuery(
            Coordinates: [[16.37, 48.20], [16.38, 48.21]],
            Profile: "flying-car");

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Profile);
    }

    [Fact]
    public void Invalid_EmptyProfile_FailsValidation()
    {
        var query = new GetDirectionsQuery(
            Coordinates: [[16.37, 48.20], [16.38, 48.21]],
            Profile: "");

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Profile);
    }

    [Theory]
    [InlineData("driving-car")]
    [InlineData("foot-walking")]
    [InlineData("cycling-regular")]
    [InlineData("wheelchair")]
    public void Valid_AllSupportedProfiles_PassValidation(string profile)
    {
        var query = new GetDirectionsQuery(
            Coordinates: [[0, 0], [1, 1]],
            Profile: profile);

        var result = _sut.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
