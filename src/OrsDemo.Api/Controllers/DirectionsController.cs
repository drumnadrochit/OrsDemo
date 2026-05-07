using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Directions.Queries;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class DirectionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DirectionsController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get a route between two or more waypoints.
    /// </summary>
    /// <param name="profile">Routing profile (e.g. driving-car, foot-walking)</param>
    /// <param name="start">Start coordinate as lon,lat</param>
    /// <param name="end">End coordinate as lon,lat</param>
    [HttpGet("{profile}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDirections(
        string profile,
        [FromQuery] string start,
        [FromQuery] string end,
        CancellationToken ct)
    {
        var startParts = start.Split(',');
        var endParts   = end.Split(',');

        var query = new GetDirectionsQuery(
            Coordinates: new[]
            {
                new[] { double.Parse(startParts[0]), double.Parse(startParts[1]) },
                new[] { double.Parse(endParts[0]),   double.Parse(endParts[1]) }
            },
            Profile: profile);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Get route(s) with full options.
    /// </summary>
    [HttpPost("{profile}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostDirections(
        string profile,
        [FromBody] DirectionsBody body,
        CancellationToken ct)
    {
        var query = new GetDirectionsQuery(
            Coordinates: body.Coordinates,
            Profile: profile,
            AlternativeRoutes: body.AlternativeRoutes,
            Language: body.Language ?? "en",
            Instructions: body.Instructions,
            Geometry: body.Geometry,
            Units: body.Units ?? "m");

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}

public record DirectionsBody(
    IReadOnlyList<double[]> Coordinates,
    bool AlternativeRoutes = false,
    string? Language = "en",
    bool Instructions = true,
    bool Geometry = true,
    string? Units = "m");
