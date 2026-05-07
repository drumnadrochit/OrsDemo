using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Elevation.Queries;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ElevationController : ControllerBase
{
    private readonly IMediator _mediator;
    public ElevationController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get elevation for a single point.
    /// GET /api/elevation/point?lon=13.4&lat=52.5
    /// </summary>
    [HttpGet("point")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetElevationPoint(
        [FromQuery] double lon,
        [FromQuery] double lat,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new GetElevationPointQuery(lon, lat), ct);
        return Ok(result);
    }

    /// <summary>
    /// Enrich a line geometry with elevation.
    /// </summary>
    [HttpPost("line")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetElevationLine(
        [FromBody] ElevationLineBody body,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new GetElevationLineQuery(body.Geometry), ct);
        return Ok(result);
    }
}

public record ElevationLineBody(IReadOnlyList<double[]> Geometry);
