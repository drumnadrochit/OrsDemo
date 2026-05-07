using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Application.Geocoding.Queries;

namespace OrsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class GeocodingController : ControllerBase
{
    private readonly IMediator _mediator;
    public GeocodingController(IMediator mediator) => _mediator = mediator;

    /// <summary>Forward geocode: text to coordinates.</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string text,
        [FromQuery] int size = 10,
        [FromQuery] string lang = "en",
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GeocodeSearchQuery(text, size, lang), ct);
        return Ok(result);
    }

    /// <summary>Autocomplete suggestions.</summary>
    [HttpGet("autocomplete")]
    public async Task<IActionResult> Autocomplete(
        [FromQuery] string text,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GeocodeAutocompleteQuery(text), ct);
        return Ok(result);
    }

    /// <summary>Structured forward geocode.</summary>
    [HttpGet("search/structured")]
    public async Task<IActionResult> StructuredSearch(
        [FromQuery] string? address,
        [FromQuery] string? neighbourhood,
        [FromQuery] string? borough,
        [FromQuery] string? locality,
        [FromQuery] string? county,
        [FromQuery] string? region,
        [FromQuery] string? postalCode,
        [FromQuery] string? country,
        [FromQuery] int size = 10,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GeocodeStructuredQuery(
            address, neighbourhood, borough, locality,
            county, region, postalCode, country, size), ct);
        return Ok(result);
    }

    /// <summary>Reverse geocode: coordinates to address.</summary>
    [HttpGet("reverse")]
    public async Task<IActionResult> Reverse(
        [FromQuery] double lon,
        [FromQuery] double lat,
        [FromQuery] int size = 1,
        [FromQuery] string lang = "en",
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GeocodeReverseQuery(lon, lat, size, lang), ct);
        return Ok(result);
    }
}
