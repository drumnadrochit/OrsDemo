using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Snapping.Queries;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class SnappingController : ControllerBase
{
    private readonly IMediator _mediator;
    public SnappingController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Snap coordinates to the nearest road network edge.
    /// </summary>
    [HttpPost("{profile}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Snap(
        string profile,
        [FromBody] SnappingBody body,
        CancellationToken ct)
    {
        var query = new SnapCoordinatesQuery(
            Locations: body.Locations,
            Profile: profile,
            Radius: body.Radius ?? 350);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}

public record SnappingBody(
    IReadOnlyList<double[]> Locations,
    double? Radius = 350);
