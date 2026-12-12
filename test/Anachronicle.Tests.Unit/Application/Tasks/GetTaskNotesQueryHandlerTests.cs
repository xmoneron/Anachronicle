using Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Application.Tasks;

/// <summary>
/// Unit tests verifying pagination, deterministic ordering, and error handling in <see cref="GetTaskNotesQueryHandler"/>.
/// </summary>
public class GetTaskNotesQueryHandlerTests
{
    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    [Fact]
    public async Task Handle_WhenPaginated_ReturnsMostRecentPageInChronologicalOrderWithHasMore()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var baseTime = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var task = new TaskRecord { Title = "Task", Objective = "DoD" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        // Include identical timestamps to verify deterministic Id tie-breaker.
        dbContext.TaskNotes.AddRange(
            new TaskNote { TaskRecordId = task.Id, Content = "Note 1", Author = "Agent", CreatedAtUtc = baseTime },
            new TaskNote { TaskRecordId = task.Id, Content = "Note 2", Author = "Agent", CreatedAtUtc = baseTime.AddMinutes(1) },
            new TaskNote { TaskRecordId = task.Id, Content = "Note 3", Author = "Agent", CreatedAtUtc = baseTime.AddMinutes(2) },
            new TaskNote { TaskRecordId = task.Id, Content = "Note 4", Author = "Agent", CreatedAtUtc = baseTime.AddMinutes(2) },
            new TaskNote { TaskRecordId = task.Id, Content = "Note 5", Author = "Agent", CreatedAtUtc = baseTime.AddMinutes(3) });
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskNotesQueryHandler(dbContext, NullLogger<GetTaskNotesQueryHandler>.Instance);

        // Act - first page (2 most recent: Note 4, Note 5 in chronological order)
        var page1 = await handler.Handle(new GetTaskNotesQuery(task.TaskId, Limit: 2, Offset: 0), CancellationToken.None);
        // Act - second page (next 2: Note 2, Note 3)
        var page2 = await handler.Handle(new GetTaskNotesQuery(task.TaskId, Limit: 2, Offset: 2), CancellationToken.None);
        // Act - last page (remaining 1: Note 1)
        var page3 = await handler.Handle(new GetTaskNotesQuery(task.TaskId, Limit: 2, Offset: 4), CancellationToken.None);

        // Assert
        page1.IsSuccess.Should().BeTrue();
        page1.Value.TotalCount.Should().Be(5);
        page1.Value.HasMore.Should().BeTrue();
        page1.Value.Notes.Select(n => n.Content).Should().ContainInOrder("Note 4", "Note 5");

        page2.IsSuccess.Should().BeTrue();
        page2.Value.HasMore.Should().BeTrue();
        page2.Value.Notes.Select(n => n.Content).Should().ContainInOrder("Note 2", "Note 3");

        page3.IsSuccess.Should().BeTrue();
        page3.Value.HasMore.Should().BeFalse();
        page3.Value.Notes.Select(n => n.Content).Should().ContainSingle().Which.Should().Be("Note 1");
    }

    [Fact]
    public async Task Handle_WhenLimitIsNull_ReturnsAllNotesChronologicallyWithHasMoreFalse()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var baseTime = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var task = new TaskRecord { Title = "Task", Objective = "DoD" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        dbContext.TaskNotes.AddRange(
            new TaskNote { TaskRecordId = task.Id, Content = "First", Author = "Agent", CreatedAtUtc = baseTime },
            new TaskNote { TaskRecordId = task.Id, Content = "Second", Author = "Xavier", CreatedAtUtc = baseTime.AddMinutes(5) });
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskNotesQueryHandler(dbContext, NullLogger<GetTaskNotesQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskNotesQuery(task.TaskId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(2);
        result.Value.HasMore.Should().BeFalse();
        result.Value.Notes.Select(n => n.Content).Should().ContainInOrder("First", "Second");
    }

    [Fact]
    public async Task Handle_WhenTaskHasNoNotes_ReturnsEmptyPage()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var task = new TaskRecord { Title = "Task", Objective = "DoD" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskNotesQueryHandler(dbContext, NullLogger<GetTaskNotesQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskNotesQuery(task.TaskId, Limit: 20), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new TaskNotesDto(task.TaskId, 0, false, []));
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsTaskNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var handler = new GetTaskNotesQueryHandler(dbContext, NullLogger<GetTaskNotesQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskNotesQuery("TSK-999"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Task.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Handle_WhenOffsetExceedsTotalCount_ReturnsEmptyPageWithTotalCountAndHasMoreFalse()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var task = new TaskRecord { Title = "Task", Objective = "DoD" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        dbContext.TaskNotes.Add(new TaskNote { TaskRecordId = task.Id, Content = "Only note", Author = "Agent" });
        await dbContext.SaveChangesAsync();

        var handler = new GetTaskNotesQueryHandler(dbContext, NullLogger<GetTaskNotesQueryHandler>.Instance);

        // Act
        var result = await handler.Handle(new GetTaskNotesQuery(task.TaskId, Limit: 10, Offset: 5), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new TaskNotesDto(task.TaskId, TotalCount: 1, HasMore: false, Notes: []));
    }
}
