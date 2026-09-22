using Anachronicle.Api.Common.Behaviors;
using Anachronicle.Api.Common.Results;
using FluentAssertions;
using FluentValidation;
using Mediator;
using Xunit;

namespace Anachronicle.Tests.Unit.Common;

/// <summary>
/// Sample command used for testing <see cref="ValidationBehavior{TMessage, TResponse}"/>.
/// </summary>
/// <param name="Name">The name property validated by test rules.</param>
public record TestCommand(string Name) : ICommand<Result<string>>;

/// <summary>
/// Validator for <see cref="TestCommand"/>.
/// </summary>
public class TestCommandValidator : AbstractValidator<TestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TestCommandValidator"/> class.
    /// </summary>
    public TestCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty.");
    }
}

/// <summary>
/// Unit tests verifying that <see cref="ValidationBehavior{TMessage, TResponse}"/> executes validation rules and short-circuits pipelines.
/// </summary>
public class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_WhenValidationFails_ShortCircuitsAndReturnsFailure()
    {
        // Arrange
        var validators = new IValidator<TestCommand>[] { new TestCommandValidator() };
        var behavior = new ValidationBehavior<TestCommand, Result<string>>(validators);
        var command = new TestCommand("");

        var nextCalled = false;
        MessageHandlerDelegate<TestCommand, Result<string>> next = (_, _) =>
        {
            nextCalled = true;
            return ValueTask.FromResult(Result<string>.Success("OK"));
        };

        // Act
        var result = await behavior.Handle(command, next, CancellationToken.None);

        // Assert
        nextCalled.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNull();
        result.Error!.Message.Should().Be("Name cannot be empty.");
    }

    [Fact]
    public async Task Handle_WhenValidationSucceeds_CallsNextDelegate()
    {
        // Arrange
        var validators = new IValidator<TestCommand>[] { new TestCommandValidator() };
        var behavior = new ValidationBehavior<TestCommand, Result<string>>(validators);
        var command = new TestCommand("Valid Name");

        var nextCalled = false;
        MessageHandlerDelegate<TestCommand, Result<string>> next = (_, _) =>
        {
            nextCalled = true;
            return ValueTask.FromResult(Result<string>.Success("Success Value"));
        };

        // Act
        var result = await behavior.Handle(command, next, CancellationToken.None);

        // Assert
        nextCalled.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("Success Value");
    }

    [Fact]
    public async Task Handle_WhenNoValidatorsRegistered_CallsNextDelegate()
    {
        // Arrange
        var validators = Array.Empty<IValidator<TestCommand>>();
        var behavior = new ValidationBehavior<TestCommand, Result<string>>(validators);
        var command = new TestCommand("Any");

        var nextCalled = false;
        MessageHandlerDelegate<TestCommand, Result<string>> next = (_, _) =>
        {
            nextCalled = true;
            return ValueTask.FromResult(Result<string>.Success("Bypassed"));
        };

        // Act
        var result = await behavior.Handle(command, next, CancellationToken.None);

        // Assert
        nextCalled.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("Bypassed");
    }
}
