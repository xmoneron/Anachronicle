using System.Text.Json;
using Anachronicle.Contracts.WorkItems;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Contracts;

public class WorkItemContractSerializationTests
{
    [Fact]
    public void WorkItemEnums_SerializeAndDeserialize_AsJsonStrings()
    {
        var now = new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);
        var dto = new WorkItemDto(
            WorkItemId: "WRK-1",
            Title: "Contracts",
            Objective: "Share DTOs",
            Type: WorkItemType.Development,
            Status: WorkItemStatus.InProgress,
            ContextSummary: null,
            ParentWorkItemId: null,
            CreatedAtUtc: now,
            UpdatedAtUtc: now,
            Todos: []);

        var json = JsonSerializer.Serialize(dto, JsonSerializerOptions.Web);

        json.Should().Contain("\"type\":\"Development\"");
        json.Should().Contain("\"status\":\"InProgress\"");

        var roundTripped = JsonSerializer.Deserialize<WorkItemDto>(json, JsonSerializerOptions.Web);
        roundTripped.Should().BeEquivalentTo(dto);
    }
}
