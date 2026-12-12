using Anachronicle.Api.Application.Tasks.Queries.GetTaskById;
using FluentValidation.TestHelper;
using Xunit;

namespace Anachronicle.Tests.Unit.Validation;

/// <summary>
/// Unit tests for <see cref="GetTaskByIdQueryValidator"/>.
/// </summary>
public class GetTaskByIdQueryValidatorTests
{
    private readonly GetTaskByIdQueryValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("TSK-0")]
    [InlineData("TSK--1")]
    [InlineData("INVALID")]
    [InlineData("ABC-12")]
    public void Validate_WhenTaskIdIsNullOrEmptyOrInvalid_HasValidationError(string? invalidTaskId)
    {
        // Arrange
        var query = new GetTaskByIdQuery(invalidTaskId!);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TaskId);
    }

    [Theory]
    [InlineData("TSK-1")]
    [InlineData("tsk-42")]
    [InlineData("TSK12")]
    [InlineData("#7")]
    [InlineData("1")]
    [InlineData("  TSK-99  ")]
    public void Validate_WhenTaskIdFormatIsValid_HasNoValidationErrors(string validTaskId)
    {
        // Arrange
        var query = new GetTaskByIdQuery(validTaskId);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
