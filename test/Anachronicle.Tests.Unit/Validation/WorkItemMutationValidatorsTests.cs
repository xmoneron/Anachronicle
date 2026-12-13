using Anachronicle.Api.Application.WorkItems.Commands.AddTodo;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateTodo;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemContext;
using Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Validation;

/// <summary>
/// Unit tests verifying input validation rules for US-03 task mutation commands.
/// </summary>
public class WorkItemMutationValidatorsTests
{
    [Theory]
    [InlineData("", 1, false)]
    [InlineData("INVALID", 1, false)]
    [InlineData("WRK-1", 0, false)]
    [InlineData("WRK-1", -3, false)]
    [InlineData("WRK-1", 4, true)]
    public void UpdateTodoValidator_ValidatesWorkItemIdAndTodoId(string taskId, int todoId, bool expectedValid)
    {
        var validator = new UpdateTodoCommandValidator();
        var result = validator.Validate(new UpdateTodoCommand(taskId, todoId, true));
        result.IsValid.Should().Be(expectedValid);
    }

    [Theory]
    [InlineData("", "Step", false)]
    [InlineData("WRK-1", "", false)]
    [InlineData("WRK-1", "   ", false)]
    [InlineData("WRK-1", "Send summary", true)]
    public void AddTodoValidator_ValidatesWorkItemIdAndDescription(string taskId, string description, bool expectedValid)
    {
        var validator = new AddTodoCommandValidator();
        var result = validator.Validate(new AddTodoCommand(taskId, description));
        result.IsValid.Should().Be(expectedValid);
    }

    [Theory]
    [InlineData("WRK-1", "", false)]
    [InlineData("WRK-1", "0", false)]
    [InlineData("WRK-1", "99", false)]
    [InlineData("WRK-1", "Open, Completed", false)]
    [InlineData("WRK-1", "Unknown", false)]
    [InlineData("INVALID", "Open", false)]
    [InlineData("WRK-1", "Open", true)]
    [InlineData("WRK-1", "inprogress", true)]
    [InlineData("WRK-1", "Paused", true)]
    [InlineData("WRK-1", "Blocked", true)]
    [InlineData("WRK-1", "Completed", true)]
    public void UpdateWorkItemStatusValidator_RejectsNumericAndInvalidStatuses(string taskId, string status, bool expectedValid)
    {
        var validator = new UpdateWorkItemStatusCommandValidator();
        var result = validator.Validate(new UpdateWorkItemStatusCommand(taskId, status));
        result.IsValid.Should().Be(expectedValid);
    }

    [Theory]
    [InlineData("", "Context", false)]
    [InlineData("WRK-1", "", false)]
    [InlineData("WRK-1", "   ", false)]
    [InlineData("WRK-1", "Updated summary", true)]
    public void UpdateWorkItemContextValidator_ValidatesWorkItemIdAndContextSummary(string taskId, string context, bool expectedValid)
    {
        var validator = new UpdateWorkItemContextCommandValidator();
        var result = validator.Validate(new UpdateWorkItemContextCommand(taskId, context));
        result.IsValid.Should().Be(expectedValid);
    }
}
