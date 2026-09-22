using Anachronicle.Api.Common.Results;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Common;

/// <summary>
/// Unit tests verifying the behavior of <see cref="Result"/>, <see cref="Result{TValue}"/>, and <see cref="ResultFactory"/>.
/// </summary>
public class ResultTests
{
    [Fact]
    public void Success_CreatesSuccessfulResultWithNullError()
    {
        // Act
        var result = Result.Success();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Failure_CreatesFailedResultWithError()
    {
        // Arrange
        var error = Error.Validation("Code", "Message");

        // Act
        var result = Result.Failure(error);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void TypedSuccess_ContainsValueAndNullError()
    {
        // Act
        Result<string> result = "Hello World";

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeNull();
        result.Value.Should().Be("Hello World");
    }

    [Fact]
    public void TypedFailure_ThrowsWhenAccessingValue()
    {
        // Arrange
        var error = Error.NotFound("Code", "Not found");
        Result<string> result = error;

        // Act
        var act = () => _ = result.Value;

        // Assert
        act.Should().Throw<InvalidOperationException>();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void ResultFactory_CreateFailure_ProducesUntypedFailure()
    {
        // Arrange
        var error = Error.Validation("Test.Code", "Test message");

        // Act
        var result = ResultFactory.CreateFailure<Result>(error);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void ResultFactory_CreateFailure_ProducesTypedFailure()
    {
        // Arrange
        var error = Error.Validation("Test.Code", "Test message");

        // Act
        var result = ResultFactory.CreateFailure<Result<int>>(error);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }
}
