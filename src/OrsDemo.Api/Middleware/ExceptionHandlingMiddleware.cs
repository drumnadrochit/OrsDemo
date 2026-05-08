using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrsDemo.Domain.Exceptions;
using System.Net;

namespace OrsDemo.Api.Middleware;

/// <summary>
/// Global exception handler — maps domain and validation exceptions to HTTP responses.
/// Uses ASP.NET Core's IExceptionHandler so the VS debugger correctly treats caught
/// exceptions as handled and does not break on them.
/// </summary>
public sealed class ExceptionHandlingMiddleware : IExceptionHandler
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger)
        => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case ValidationException vex:
                _logger.LogWarning("Validation failed: {Errors}", vex.Message);
                await WriteProblemAsync(context,
                    (int)HttpStatusCode.BadRequest, "Validation Error", vex.Message,
                    new Dictionary<string, object?> { ["errors"] = vex.Errors.Select(e => e.ErrorMessage).ToList() },
                    cancellationToken);
                return true;

            case OrsApiException oex:
                var statusCode = oex.StatusCode >= 400 && oex.StatusCode < 500
                    ? (int)HttpStatusCode.BadRequest
                    : (int)HttpStatusCode.BadGateway;
                _logger.LogWarning(oex, "ORS API error {OrsStatusCode}", oex.StatusCode);
                await WriteProblemAsync(context, statusCode, "ORS API Error", oex.Message,
                    extensions: null, cancellationToken);
                return true;

            case DomainException dex:
                _logger.LogError(dex, "Domain error");
                await WriteProblemAsync(context,
                    (int)HttpStatusCode.UnprocessableEntity, "Domain Error", dex.Message,
                    extensions: null, cancellationToken);
                return true;

            default:
                _logger.LogError(exception, "Unexpected error");
                await WriteProblemAsync(context,
                    (int)HttpStatusCode.InternalServerError, "Server Error",
                    "An unexpected error occurred.", extensions: null, cancellationToken);
                return true;
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext context, int status, string title, string detail,
        Dictionary<string, object?>? extensions, CancellationToken ct)
    {
        var problem = new ProblemDetails { Status = status, Title = title, Detail = detail };
        if (extensions is not null)
            foreach (var (k, v) in extensions)
                problem.Extensions[k] = v;

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem, ct);
    }
}
