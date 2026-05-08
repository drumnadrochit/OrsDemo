using FluentAssertions;
using MediatR;
using Microsoft.Extensions.Logging;
using NSubstitute;
using OrsDemo.Application.Common.Behaviors;

namespace OrsDemo.Tests.Application;

public class LoggingBehaviorTests
{
    public sealed record PingRequest : IRequest<string>;

    private static LoggingBehavior<PingRequest, string> CreateSut()
    {
        var logger = Substitute.For<ILogger<LoggingBehavior<PingRequest, string>>>();
        return new LoggingBehavior<PingRequest, string>(logger);
    }

    [Fact]
    public async Task Handle_SuccessfulNext_ReturnsResult()
    {
        var sut  = CreateSut();
        var next = Substitute.For<RequestHandlerDelegate<string>>();
        next().Returns("pong");

        var result = await sut.Handle(new PingRequest(), next, CancellationToken.None);

        result.Should().Be("pong");
        await next.Received(1)();
    }

    [Fact]
    public async Task Handle_NextThrows_RethrowsException()
    {
        var sut  = CreateSut();
        var next = Substitute.For<RequestHandlerDelegate<string>>();
        next().Returns<string>(_ => throw new InvalidOperationException("boom"));

        var act = async () => await sut.Handle(new PingRequest(), next, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("boom");
    }
}
