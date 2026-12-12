using Anachronicle.Api.Application.Tasks.Mapping;
using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Anachronicle.Api.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application.Tasks;

/// <summary>
/// Unit tests verifying <see cref="TaskResponseMapper"/> field mapping and deterministic todo ordering.
/// </summary>
public class TaskResponseMapperTests
{
    [Fact]
    public void ToResponseDto_MapsFieldsAndOrdersTodosByOrderIndexThenId()
    {
        // Arrange
        var created = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var updated = new DateTimeOffset(2026, 12, 12, 11, 30, 0, TimeSpan.Zero);
        var task = new TaskRecord
        {
            Id = 42,
            Title = "Implement mapper",
            Objective = "Centralize DTO mapping",
            Type = TaskRecordType.Development,
            Status = TaskRecordStatus.InProgress,
            ContextSummary = "Shared mapper context",
            ParentTaskId = 7,
            CreatedAtUtc = created,
            UpdatedAtUtc = updated,
            Todos =
            [
                new TodoItem { Id = 12, OrderIndex = 1, Description = "Second tie-breaker", IsCompleted = false, CreatedAtUtc = created },
                new TodoItem { Id = 10, OrderIndex = 1, Description = "First tie-breaker", IsCompleted = true, CreatedAtUtc = created, CompletedAtUtc = updated },
                new TodoItem { Id = 15, OrderIndex = 0, Description = "Top item", IsCompleted = false, CreatedAtUtc = created }
            ]
        };

        var expected = new TaskResponseDto(
            TaskId: "TSK-42",
            Title: "Implement mapper",
            Objective: "Centralize DTO mapping",
            Type: "Development",
            Status: "InProgress",
            ContextSummary: "Shared mapper context",
            ParentTaskId: "TSK-7",
            CreatedAtUtc: created,
            UpdatedAtUtc: updated,
            Todos:
            [
                new TodoItemResponseDto(15, 0, "Top item", false, created, null),
                new TodoItemResponseDto(10, 1, "First tie-breaker", true, created, updated),
                new TodoItemResponseDto(12, 1, "Second tie-breaker", false, created, null)
            ]);

        // Act
        var dto = task.ToResponseDto();

        // Assert
        dto.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
    }

    [Fact]
    public void ToResponseDto_WhenParentTaskIdIsNull_MapsNullParentTaskId()
    {
        // Arrange
        var created = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var updated = new DateTimeOffset(2026, 12, 12, 10, 30, 0, TimeSpan.Zero);
        var task = new TaskRecord
        {
            Id = 1,
            Title = "Root task",
            Objective = "DoD",
            ParentTaskId = null,
            CreatedAtUtc = created,
            UpdatedAtUtc = updated
        };

        var expected = new TaskResponseDto(
            TaskId: "TSK-1",
            Title: "Root task",
            Objective: "DoD",
            Type: "Development",
            Status: "Open",
            ContextSummary: null,
            ParentTaskId: null,
            CreatedAtUtc: created,
            UpdatedAtUtc: updated,
            Todos: []);

        // Act
        var dto = task.ToResponseDto();

        // Assert
        dto.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
    }
}
