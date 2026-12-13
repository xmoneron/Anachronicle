using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Contracts.WorkItems;
using FluentAssertions;
using Xunit;
using ContractWorkItemStatus = Anachronicle.Contracts.WorkItems.WorkItemStatus;
using ContractWorkItemType = Anachronicle.Contracts.WorkItems.WorkItemType;
using DomainWorkItemStatus = Anachronicle.Api.Domain.Entities.WorkItemStatus;
using DomainWorkItemType = Anachronicle.Api.Domain.Entities.WorkItemType;

namespace Anachronicle.Tests.Unit.Application.WorkItems;

/// <summary>
/// Unit tests verifying <see cref="WorkItemContractMapper"/> field mapping and deterministic todo ordering.
/// </summary>
public class WorkItemContractMapperTests
{
    [Fact]
    public void ToWorkItemDto_MapsFieldsAndOrdersTodosByIdAscending()
    {
        // Arrange
        var created = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var updated = new DateTimeOffset(2026, 12, 12, 11, 30, 0, TimeSpan.Zero);
        var workItem = new WorkItem
        {
            Id = 42,
            Title = "Implement mapper",
            Objective = "Centralize DTO mapping",
            Type = DomainWorkItemType.Development,
            Status = DomainWorkItemStatus.InProgress,
            ContextSummary = "Shared mapper context",
            ParentWorkItemId = 7,
            CreatedAtUtc = created,
            UpdatedAtUtc = updated,
            Todos =
            [
                new TodoItem { Id = 12, Description = "Second item", IsCompleted = false, CreatedAtUtc = created },
                new TodoItem { Id = 10, Description = "First item", IsCompleted = true, CreatedAtUtc = created, CompletedAtUtc = updated },
                new TodoItem { Id = 15, Description = "Third item", IsCompleted = false, CreatedAtUtc = created }
            ]
        };

        var expected = new WorkItemDto(
            WorkItemId: "WRK-42",
            Title: "Implement mapper",
            Objective: "Centralize DTO mapping",
            Type: ContractWorkItemType.Development,
            Status: ContractWorkItemStatus.InProgress,
            ContextSummary: "Shared mapper context",
            ParentWorkItemId: "WRK-7",
            CreatedAtUtc: created,
            UpdatedAtUtc: updated,
            Todos:
            [
                new TodoItemDto(10, "First item", true, created, updated),
                new TodoItemDto(12, "Second item", false, created, null),
                new TodoItemDto(15, "Third item", false, created, null)
            ]);

        // Act
        var dto = workItem.ToWorkItemDto();

        // Assert
        dto.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
    }

    [Fact]
    public void ToWorkItemDto_WhenParentWorkItemIdIsNull_MapsNullParentWorkItemId()
    {
        // Arrange
        var created = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var updated = new DateTimeOffset(2026, 12, 12, 10, 30, 0, TimeSpan.Zero);
        var workItem = new WorkItem
        {
            Id = 1,
            Title = "Root work item",
            Objective = "DoD",
            ParentWorkItemId = null,
            CreatedAtUtc = created,
            UpdatedAtUtc = updated
        };

        var expected = new WorkItemDto(
            WorkItemId: "WRK-1",
            Title: "Root work item",
            Objective: "DoD",
            Type: ContractWorkItemType.Development,
            Status: ContractWorkItemStatus.Open,
            ContextSummary: null,
            ParentWorkItemId: null,
            CreatedAtUtc: created,
            UpdatedAtUtc: updated,
            Todos: []);

        // Act
        var dto = workItem.ToWorkItemDto();

        // Assert
        dto.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
    }
}
