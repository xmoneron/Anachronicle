using Anachronicle.Api.Application.WorkItems.Commands.AddWorkItemNote;
using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Infrastructure.Persistence;
using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using Xunit;

namespace Anachronicle.Tests.Unit.Application.WorkItems;

/// <summary>
/// Unit tests verifying note appending, default author fallback, and event publishing in <see cref="AddWorkItemNoteCommandHandler"/>.
/// </summary>
public class AddWorkItemNoteCommandHandlerTests
{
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
        var task = new WorkItem { Title = "Task", Objective = "DoD" };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new AddWorkItemNoteCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<AddWorkItemNoteCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddWorkItemNoteCommand(task.WorkItemId, "  Switched to projection  "), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.WorkItemId.Should().Be(task.WorkItemId);
        result.Value.NoteId.Should().BeGreaterThan(0);
        result.Value.Author.Should().Be("Agent");
        result.Value.CreatedAtUtc.Should().Be(fixedNow);
        result.Value.WorkItemUpdatedAtUtc.Should().Be(fixedNow);

        var persistedNote = await dbContext.WorkItemNotes.AsNoTracking().SingleAsync();
        persistedNote.Content.Should().Be("Switched to projection");
        persistedNote.Author.Should().Be("Agent");
        persistedNote.WorkItemId.Should().Be(task.Id);

        await publisher.Received(1).Publish(
            Arg.Is<WorkItemUpdatedEvent>(e => e.WorkItem.WorkItemId == task.WorkItemId && e.OccurredAtUtc == fixedNow),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenAuthorIsProvided_TrimsAndPersistsAuthor()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();
        var publisher = Substitute.For<IPublisher>();
        var fixedNow = new DateTimeOffset(2026, 12, 12, 14, 30, 0, TimeSpan.Zero);
        var task = new WorkItem { Title = "Task", Objective = "DoD" };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new AddWorkItemNoteCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<AddWorkItemNoteCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddWorkItemNoteCommand(task.WorkItemId, "Reviewed PR", "  Xavier  "), CancellationToken.None);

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
        var task = new WorkItem { Title = "Task", Objective = "DoD" };
        dbContext.WorkItems.Add(task);
        await dbContext.SaveChangesAsync();

        var handler = new AddWorkItemNoteCommandHandler(
            dbContext,
            publisher,
            new FakeTimeProvider(fixedNow),
            NullLogger<AddWorkItemNoteCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddWorkItemNoteCommand(task.WorkItemId, "Note", "   "), CancellationToken.None);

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
        var handler = new AddWorkItemNoteCommandHandler(
            dbContext,
            publisher,
            TimeProvider.System,
            NullLogger<AddWorkItemNoteCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(new AddWorkItemNoteCommand("WRK-999", "Orphan note"), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WorkItem.NotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
        await publisher.DidNotReceive().Publish(Arg.Any<WorkItemUpdatedEvent>(), Arg.Any<CancellationToken>());
    }
}
