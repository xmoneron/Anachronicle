using Anachronicle.Api.Application.Tasks.Commands.AddTodo;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskContext;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;
using Anachronicle.Api.Application.Tasks.Commands.UpdateTodo;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Validation;

/// <summary>
/// Unit tests verifying input validation rules for US-03 task mutation commands.
/// </summary>
public class TaskMutationValidatorsTests
{
    [Theory]
    [InlineData("", 1, false)]
    [InlineData("INVALID", 1, false)]
    [InlineData("TSK-1", 0, false)]
    [InlineData("TSK-1", -3, false)]
    [InlineData("TSK-1", 4, true)]
    public void UpdateTodoValidator_ValidatesTaskIdAndTodoId(string taskId, int todoId, bool expectedValid)
    {
        var validator = new UpdateTodoCommandValidator();
        var result = validator.Validate(new UpdateTodoCommand(taskId, todoId, true));
        result.IsValid.Should().Be(expectedValid);
    }

    [Theory]
    [InlineData("", "Step", false)]
    [InlineData("TSK-1", "", false)]
    [InlineData("TSK-1", "   ", false)]
    [InlineData("TSK-1", "Send summary", true)]
    public void AddTodoValidator_ValidatesTaskIdAndDescription(string taskId, string description, bool expectedValid)
    {
        var validator = new AddTodoCommandValidator();
        var result = validator.Validate(new AddTodoCommand(taskId, description));
        result.IsValid.Should().Be(expectedValid);
    }

    [Theory]
    [InlineData("TSK-1", "", false)]
    [InlineData("TSK-1", "0", false)]
    [InlineData("TSK-1", "99", false)]
    [InlineData("TSK-1", "Open, Completed", false)]
    [InlineData("TSK-1", "Unknown", false)]
    [InlineData("INVALID", "Open", false)]
    [InlineData("TSK-1", "Open", true)]
    [InlineData("TSK-1", "inprogress", true)]
    [InlineData("TSK-1", "Paused", true)]
    [InlineData("TSK-1", "Blocked", true)]
    [InlineData("TSK-1", "Completed", true)]
    public void UpdateTaskStatusValidator_RejectsNumericAndInvalidStatuses(string taskId, string status, bool expectedValid)
    {
        var validator = new UpdateTaskStatusCommandValidator();
        var result = validator.Validate(new UpdateTaskStatusCommand(taskId, status));
        result.IsValid.Should().Be(expectedValid);
    }

    [Theory]
    [InlineData("", "Context", false)]
    [InlineData("TSK-1", "", false)]
    [InlineData("TSK-1", "   ", false)]
    [InlineData("TSK-1", "Updated summary", true)]
    public void UpdateTaskContextValidator_ValidatesTaskIdAndContextSummary(string taskId, string context, bool expectedValid)
    {
        var validator = new UpdateTaskContextCommandValidator();
        var result = validator.Validate(new UpdateTaskContextCommand(taskId, context));
        result.IsValid.Should().Be(expectedValid);
    }
}
