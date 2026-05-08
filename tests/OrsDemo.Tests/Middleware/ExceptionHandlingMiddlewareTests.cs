using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using OrsDemo.Api.Middleware;
using OrsDemo.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace OrsDemo.Tests.Middleware;

public class ExceptionHandlingMiddlewareTests
{
    private static (ExceptionHandlingMiddleware Middleware, DefaultHttpContext Context, MemoryStream Body)
        Setup(Exception exceptionToThrow)
    {
        var logger = NullLogger<ExceptionHandlingMiddleware>.Instance;
        RequestDelegate next = _ => throw exceptionToThrow;
        var middleware = new ExceptionHandlingMiddleware(next, logger);

        var ctx = new DefaultHttpContext();
        var body = new MemoryStream();
        ctx.Response.Body = body;

        return (middleware, ctx, body);
    }

    private static async Task<JsonDocument> ReadResponseBody(MemoryStream body)
    {
        body.Seek(0, SeekOrigin.Begin);
        return await JsonDocument.ParseAsync(body);
    }

    [Fact]
    public async Task ValidationException_Returns400WithErrors()
    {
        var failures = new[] { new ValidationFailure("Field", "Field is required.") };
        var (mw, ctx, body) = Setup(new ValidationException(failures));

        await mw.InvokeAsync(ctx);

        ctx.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        var doc = await ReadResponseBody(body);
        doc.RootElement.GetProperty("title").GetString().Should().Be("Validation Error");
    }

    [Fact]
    public async Task OrsApiException_ReturnsCorrectStatusCode()
    {
        var (mw, ctx, body) = Setup(new OrsApiException(429, "Rate limit exceeded"));

        await mw.InvokeAsync(ctx);

        ctx.Response.StatusCode.Should().Be(429);
        var doc = await ReadResponseBody(body);
        doc.RootElement.GetProperty("title").GetString().Should().Be("ORS API Error");
    }

    [Fact]
    public async Task DomainException_Returns422()
    {
        var (mw, ctx, body) = Setup(new DomainException("Invalid domain state"));

        await mw.InvokeAsync(ctx);

        ctx.Response.StatusCode.Should().Be((int)HttpStatusCode.UnprocessableEntity);
        var doc = await ReadResponseBody(body);
        doc.RootElement.GetProperty("title").GetString().Should().Be("Domain Error");
    }

    [Fact]
    public async Task UnhandledException_Returns500()
    {
        var (mw, ctx, body) = Setup(new InvalidOperationException("unexpected boom"));

        await mw.InvokeAsync(ctx);

        ctx.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        var doc = await ReadResponseBody(body);
        doc.RootElement.GetProperty("title").GetString().Should().Be("Server Error");
    }

    [Fact]
    public async Task NoException_PassesThrough_Returns200()
    {
        var logger = NullLogger<ExceptionHandlingMiddleware>.Instance;
        RequestDelegate next = ctx => { ctx.Response.StatusCode = 200; return Task.CompletedTask; };
        var mw = new ExceptionHandlingMiddleware(next, logger);
        var ctx = new DefaultHttpContext();

        await mw.InvokeAsync(ctx);

        ctx.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvalidCoordinateException_Returns422()
    {
        var (mw, ctx, body) = Setup(new InvalidCoordinateException(999, 999));

        await mw.InvokeAsync(ctx);

        ctx.Response.StatusCode.Should().Be((int)HttpStatusCode.UnprocessableEntity);
    }
}
