using FluentAssertions;
using FluentValidation.TestHelper;
using OrsDemo.Application.Matrix.Queries;

namespace OrsDemo.Tests.Application;

public class GetMatrixQueryValidatorTests
{
    private readonly GetMatrixQueryValidator _sut = new();

    [Fact]
    public void Valid_TwoLocations_KnownProfile_PassesValidation()
    {
        var query = new GetMatrixQuery(
            Locations: [[16.37, 48.20], [16.38, 48.21]],
            Profile: "driving-car");

        var result = _sut.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_OneLocation_FailsValidation()
    {
        var query = new GetMatrixQuery(
            Locations: [[16.37, 48.20]],
            Profile: "driving-car");

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Locations)
              .WithErrorMessage("Matrix requires at least two locations.");
    }

    [Fact]
    public void Invalid_EmptyLocations_FailsValidation()
    {
        var query = new GetMatrixQuery(Locations: [], Profile: "driving-car");

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Locations);
    }

    [Fact]
    public void Invalid_UnknownProfile_FailsValidation()
    {
        var query = new GetMatrixQuery(
            Locations: [[0, 0], [1, 1]],
            Profile: "hovercraft");

        var result = _sut.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Profile);
    }

    [Theory]
    [InlineData("driving-car")]
    [InlineData("cycling-regular")]
    [InlineData("foot-walking")]
    public void Valid_LotsOfLocations_PassValidation(string profile)
    {
        var locs = Enumerable.Range(0, 5)
            .Select(i => new double[] { i, i })
            .ToList();

        var query = new GetMatrixQuery(Locations: locs, Profile: profile);

        var result = _sut.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
