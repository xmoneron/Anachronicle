using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using FluentValidation.TestHelper;
using Xunit;

namespace Anachronicle.Tests.Unit.Validation;

/// <summary>
/// Unit tests verifying the validation rules of <see cref="TaskInitializeCommandValidator"/>.
/// </summary>
public class TaskInitializeCommandValidatorTests
{
    private readonly TaskInitializeCommandValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WhenTitleIsNullOrEmptyOrWhitespace_HasValidationError(string? title)
    {
        // Arrange
        var command = new TaskInitializeCommand(Title: title!, Objective: "Valid Objective");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WhenObjectiveIsNullOrEmptyOrWhitespace_HasValidationError(string? objective)
    {
        // Arrange
        var command = new TaskInitializeCommand(Title: "Valid Title", Objective: objective!);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Objective);
    }

    [Theory]
    [InlineData("InvalidType")]
    [InlineData("Unknown")]
    [InlineData("0")]
    [InlineData("123")]
    [InlineData("-1")]
    public void Validate_WhenTypeIsInvalid_HasValidationError(string invalidType)
    {
        // Arrange
        var command = new TaskInitializeCommand(Title: "Valid Title", Objective: "Valid Objective", Type: invalidType);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Type)
            .WithErrorMessage($"Invalid task type '{invalidType}'. Valid types are: Development, Analysis, General.");
    }

    [Theory]
    [InlineData("not-a-task")]
    [InlineData("ABC")]
    [InlineData("TSK-0")]
    [InlineData("TSK--1")]
    [InlineData("#-5")]
    public void Validate_WhenParentTaskIdFormatIsInvalid_HasValidationError(string invalidParentId)
    {
        // Arrange
        var command = new TaskInitializeCommand(Title: "Valid Title", Objective: "Valid Objective", ParentTaskId: invalidParentId);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ParentTaskId)
            .WithErrorMessage($"Invalid parent task identifier format '{invalidParentId}'.");
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("development")]
    [InlineData("Analysis")]
    [InlineData("General")]
    [InlineData(null)]
    [InlineData("")]
    public void Validate_WhenCommandIsValid_HasNoValidationErrors(string? type)
    {
        // Arrange
        var command = new TaskInitializeCommand(
            Title: "Valid Title",
            Objective: "Valid Objective",
            Type: type,
            Context: "Some notes",
            InitialTodos: ["Step 1", "Step 2"],
            ParentTaskId: "TSK-1");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
