using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using OrsDemo.Application.Common.Behaviors;

namespace OrsDemo.Tests.Application;

public class ValidationBehaviorTests
{
    public sealed record TestRequest(string? Value) : IRequest<string>;

    public sealed class TestValidator : AbstractValidator<TestRequest>
    {
        public TestValidator() =>
            RuleFor(x => x.Value).NotEmpty().WithMessage("Value is required.");
    }

    private static ValidationBehavior<TestRequest, string> CreateSut(params IValidator<TestRequest>[] validators)
        => new(validators);

    [Fact]
    public async Task Handle_NoValidators_CallsNext()
    {
        var sut = CreateSut();
        var next = Substitute.For<RequestHandlerDelegate<string>>();
        next().Returns("ok");

        var result = await sut.Handle(new TestRequest("anything"), next, CancellationToken.None);

        result.Should().Be("ok");
        await next.Received(1)();
    }

    [Fact]
    public async Task Handle_ValidRequest_CallsNext()
    {
        var sut = CreateSut(new TestValidator());
        var next = Substitute.For<RequestHandlerDelegate<string>>();
        next().Returns("ok");

        var result = await sut.Handle(new TestRequest("hello"), next, CancellationToken.None);

        result.Should().Be("ok");
        await next.Received(1)();
    }

    [Fact]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var sut = CreateSut(new TestValidator());
        var next = Substitute.For<RequestHandlerDelegate<string>>();

        var act = async () => await sut.Handle(new TestRequest(null), next, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Value is required*");
        await next.DidNotReceive()();
    }

    [Fact]
    public async Task Handle_MultipleValidators_AggregatesErrors()
    {
        var v1 = new TestValidator();
        var v2 = new TestValidator();
        var sut = CreateSut(v1, v2);
        var next = Substitute.For<RequestHandlerDelegate<string>>();

        var act = async () => await sut.Handle(new TestRequest(null), next, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<ValidationException>();
        ex.Which.Errors.Should().HaveCountGreaterThanOrEqualTo(2); // each validator contributes at least 1 error
    }
}
