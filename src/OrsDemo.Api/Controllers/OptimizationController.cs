using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Optimization.Commands;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class OptimizationController : ControllerBase
{
    private readonly IMediator _mediator;
    public OptimizationController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Solve a Vehicle Routing Problem.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Optimize(
        [FromBody] OptimizeRoutesCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }
}
