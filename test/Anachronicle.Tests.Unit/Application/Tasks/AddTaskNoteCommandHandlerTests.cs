using Anachronicle.Api.Application.Tasks.Commands.AddTaskNote;
using Anachronicle.Api.Application.Tasks.Events;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Anachronicle.Tests.Unit.Application.Tasks;

/// <summary>
/// Unit tests verifying note appending, default author fallback, and event publishing in <see cref="AddTaskNoteCommandHandler"/>.
/// </summary>
public class AddTaskNoteCommandHandlerTests
{
    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private static AnachronicleDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AnachronicleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AnachronicleDbContext(options);
    }

    [Fact]
    public async Task Handle_WhenAuthorIsOmitted_DefaultsToAgentAndPublishesUpdate()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 14, 0, 0, TimeSpan.Zero);
        var task = new TaskRecord { Title = "Task", Objective = "DoD" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new AddTaskNoteCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<AddTaskNoteCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTaskNoteCommand(task.TaskId, "  Switched to projection  "), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TaskId.Should().Be(task.TaskId);
        result.Value.NoteId.Should().BeGreaterThan(0);
        result.Value.Author.Should().Be("Agent");
        result.Value.CreatedAtUtc.Should().Be(fixedNow);
        result.Value.TaskUpdatedAtUtc.Should().Be(fixedNow);

        var persistedNote = await dbContext.TaskNotes.AsNoTracking().SingleAsync();
        persistedNote.Content.Should().Be("Switched to projection");
        persistedNote.Author.Should().Be("Agent");
        persistedNote.TaskRecordId.Should().Be(task.Id);

        await publisher.Received(1).Publish(
            Arg.Is<TaskUpdatedEvent>(e => e.Task.TaskId == task.TaskId && e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenAuthorIsProvided_TrimsAndPersistsAuthor()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 14, 30, 0, TimeSpan.Zero);
        var task = new TaskRecord { Title = "Task", Objective = "DoD" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new AddTaskNoteCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<AddTaskNoteCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTaskNoteCommand(task.TaskId, "Reviewed PR", "  Xavier  "), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Author.Should().Be("Xavier");
    }

    [Fact]
    public async Task Handle_WhenAuthorIsWhitespace_DefaultsToAgent()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 14, 45, 0, TimeSpan.Zero);
        var task = new TaskRecord { Title = "Task", Objective = "DoD" };
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new AddTaskNoteCommandHandler(
            dbContext,
            publisher,
            new FixedTimeProvider(fixedNow),
            NullLogger<AddTaskNoteCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTaskNoteCommand(task.TaskId, "Note", "   "), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Author.Should().Be("Agent");
    }

    [Fact]
    public async Task Handle_WhenTaskDoesNotExist_ReturnsTaskNotFound()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var handler = new AddTaskNoteCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<AddTaskNoteCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddTaskNoteCommand("TSK-999", "Orphan note"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("Task.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
        await publisher.DidNotReceive().Publish(Arg.Any<TaskUpdatedEvent>(), Arg.Any<CancellationToken>());
    }
}
