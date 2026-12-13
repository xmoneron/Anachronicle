using Anachronicle.Api.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Domain;

/// <summary>
/// Unit tests verifying default initialization and computed properties of <see cref="WorkItem"/> and <see cref="TodoItem"/>.
/// </summary>
public class WorkItemTests
{
    [Theory]
    [InlineData(1, "WRK-1")]
    [InlineData(42, "WRK-42")]
    [InlineData(999, "WRK-999")]
    public void WorkItemId_WhenIdIsSet_ReturnsFormattedString(int id, string expected)
    {
        // Arrange
        var task = new WorkItem { Id = id };

        // Act & Assert
        task.WorkItemId.Should().Be(expected);
    }

    [Fact]
    public void WorkItem_DefaultValues_AreInitializedCorrectly()
    {
        // Arrange & Act
        var task = new WorkItem();

        // Assert
        task.Status.Should().Be(WorkItemStatus.Open);
        task.Type.Should().Be(WorkItemType.Development);
        task.Todos.Should().NotBeNull().And.BeEmpty();
        task.SubWorkItems.Should().NotBeNull().And.BeEmpty();
        task.CreatedAtUtc.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        task.UpdatedAtUtc.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        task.CompletedAtUtc.Should().BeNull();
        task.ParentWorkItemId.Should().BeNull();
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
