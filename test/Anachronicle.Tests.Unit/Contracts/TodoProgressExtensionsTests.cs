using Anachronicle.Contracts.WorkItems;
using FluentAssertions;
using Xunit;

namespace Anachronicle.Tests.Unit.Contracts;

public class TodoProgressExtensionsTests
{
    [Fact]
    public void GetProgress_EmptyList_ReturnsZeroCountsAndPercentage()
    {
        IReadOnlyList<TodoItemDto> todos = [];

        var progress = todos.GetProgress();

        progress.Should().Be(new TodoProgress(0, 0, 0));
    }

    [Fact]
    public void GetProgress_PartiallyCompleted_ComputesRoundedPercentage()
    {
        var now = DateTimeOffset.UtcNow;
        IReadOnlyList<TodoItemDto> todos =
        [
            new(1, "First", true, now, now),
            new(2, "Second", false, now, null),
            new(3, "Third", false, now, null)
        ];

        var progress = todos.GetProgress();

        progress.Should().Be(new TodoProgress(1, 3, 33));
    }

    [Fact]
    public void GetProgress_AllCompleted_ReturnsOneHundredPercent()
    {
        var now = DateTimeOffset.UtcNow;
        IReadOnlyList<TodoItemDto> todos =
        [
            new(1, "First", true, now, now),
            new(2, "Second", true, now, now)
        ];

        var progress = todos.GetProgress();

        progress.Should().Be(new TodoProgress(2, 2, 100));
    }
}
