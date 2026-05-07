using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Isochrones.Queries;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class IsochronesController : ControllerBase
{
    private readonly IMediator _mediator;
    public IsochronesController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Compute isochrone reachability polygons.
    /// </summary>
    [HttpPost("{profile}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetIsochrones(
        string profile,
        [FromBody] IsochronesBody body,
        CancellationToken ct)
    {
        var query = new GetIsochronesQuery(
            Locations: body.Locations,
            Profile: profile,
            Range: body.Range,
            RangeType: body.RangeType ?? "time",
            Interval: body.Interval,
            Smoothing: body.Smoothing ?? true);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}

public record IsochronesBody(
    IReadOnlyList<double[]> Locations,
    IReadOnlyList<double> Range,
    string? RangeType = "time",
    double? Interval = null,
    bool? Smoothing = true);
