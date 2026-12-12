using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying query handling, SQL projection, status filtering, and ordering of <c>GetActiveTasksSummaryQueryHandler</c>.
/// </summary>
public class GetActiveTasksSummaryQueryHandlerTests
{
    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Handle_WhenNoActiveTasksExist_ReturnsEmptyList() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Handle_FiltersOutCompletedTasks_AndIncludesOpenInProgressPausedBlocked() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Handle_ProjectsTodoCountsAndParentTaskId_OrderedByUpdatedAtDesc() => Task.CompletedTask;
}
