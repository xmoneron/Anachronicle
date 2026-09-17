using Anachronicle.Api.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Domain;

/// <summary>
/// Unit tests verifying default initialization and computed properties of <see cref="TaskRecord"/> and <see cref="TodoItem"/>.
/// </summary>
public class TaskRecordTests
{
    [Theory]
    [InlineData(1, "TSK-1")]
    [InlineData(42, "TSK-42")]
    [InlineData(999, "TSK-999")]
    public void TaskId_WhenIdIsSet_ReturnsFormattedString(int id, string expected)
    {
        // Arrange
        var task = new TaskRecord { Id = id };

        // Act & Assert
        task.TaskId.Should().Be(expected);
    }

    [Fact]
    public void TaskRecord_DefaultValues_AreInitializedCorrectly()
    {
        // Arrange & Act
        var task = new TaskRecord();

        // Assert
        task.Status.Should().Be(TaskRecordStatus.Open);
        task.Type.Should().Be(TaskRecordType.Development);
        task.Todos.Should().NotBeNull().And.BeEmpty();
        task.SubTasks.Should().NotBeNull().And.BeEmpty();
        task.CreatedAtUtc.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        task.UpdatedAtUtc.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        task.CompletedAtUtc.Should().BeNull();
        task.ParentTaskId.Should().BeNull();
        task.ContextSummary.Should().BeNull();
    }

    [Fact]
    public void TodoItem_DefaultValues_AreInitializedCorrectly()
    {
        // Arrange & Act
        var todo = new TodoItem();

        // Assert
        todo.IsCompleted.Should().BeFalse();
        todo.Description.Should().BeEmpty();
        todo.CreatedAtUtc.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        todo.CompletedAtUtc.Should().BeNull();
    }
}
