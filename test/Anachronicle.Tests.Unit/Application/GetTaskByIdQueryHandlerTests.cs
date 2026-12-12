using Xunit;

namespace Anachronicle.Tests.Unit.Application;

/// <summary>
/// Unit tests verifying read-only retrieval, status coverage, relationships, and error handling of <c>GetTaskByIdQueryHandler</c>.
/// </summary>
public class GetTaskByIdQueryHandlerTests
{
    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Handle_WhenTaskExists_ReturnsFullDetailWithoutMutatingStatus() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Handle_WhenTaskIsCompleted_ReturnsDetailWithCompletedAtUtc() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Handle_AcceptsNumericAndTskPrefixedIdentifiers() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Handle_IncludesOrderedTodosParentReferenceAndSubTasks() => Task.CompletedTask;

    [Fact(Skip = "Walking skeleton — Step 2")]
    public Task Handle_WhenTaskDoesNotExist_ReturnsNotFoundError() => Task.CompletedTask;
}
