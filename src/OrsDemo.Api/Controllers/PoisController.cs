using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Pois.Queries;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class PoisController : ControllerBase
{
    private readonly IMediator _mediator;
    public PoisController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Retrieve Points of Interest near a geometry.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPois([FromBody] PoisBody body, CancellationToken ct)
    {
        var query = new GetPoisQuery(
            RequestType: body.Request ?? "pois",
            GeoJson: body.GeoJson,
            Buffer: body.Buffer,
            CategoryGroupIds: body.CategoryGroupIds,
            CategoryIds: body.CategoryIds,
            Limit: body.Limit ?? 200,
            SortByDistance: body.SortByDistance ?? false);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}

public record PoisBody(
    string GeoJson,
    double Buffer,
    string? Request = "pois",
    IReadOnlyList<int>? CategoryGroupIds = null,
    IReadOnlyList<int>? CategoryIds = null,
    int? Limit = 200,
    bool? SortByDistance = false);
