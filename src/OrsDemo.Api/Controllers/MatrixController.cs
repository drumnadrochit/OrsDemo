using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Matrix.Queries;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class MatrixController : ControllerBase
{
    private readonly IMediator _mediator;
    public MatrixController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Compute a duration/distance matrix.
    /// </summary>
    [HttpPost("{profile}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMatrix(
        string profile,
        [FromBody] MatrixBody body,
        CancellationToken ct)
    {
        var query = new GetMatrixQuery(
            Locations: body.Locations,
            Profile: profile,
            Sources: body.Sources,
            Destinations: body.Destinations,
            Metrics: body.Metrics,
            Units: body.Units ?? "m");

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}

public record MatrixBody(
    IReadOnlyList<double[]> Locations,
    IReadOnlyList<int>? Sources = null,
    IReadOnlyList<int>? Destinations = null,
    IReadOnlyList<string>? Metrics = null,
    string? Units = "m");
