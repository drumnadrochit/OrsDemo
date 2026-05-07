using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Export.Queries;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ExportController : ControllerBase
{
    private readonly IMediator _mediator;
    public ExportController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Export the routing graph within a bounding box.
    /// </summary>
    [HttpPost("{profile}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Export(
        string profile,
        [FromBody] ExportBody body,
        CancellationToken ct)
    {
        var query = new ExportGraphQuery(
            MinLon: body.BBox[0],
            MinLat: body.BBox[1],
            MaxLon: body.BBox[2],
            MaxLat: body.BBox[3],
            Profile: profile,
            Format: body.Format ?? "json");

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}

public record ExportBody(double[] BBox, string? Format = "json");
