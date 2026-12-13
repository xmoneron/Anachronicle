using Anachronicle.Api.Application.WorkItems.Events;
using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Common.Results;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using Anachronicle.Api.Infrastructure.Logging;
using Anachronicle.Api.Infrastructure.Persistence;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;

/// <summary>
/// Handles the execution of <see cref="WorkItemInitializeCommand"/> to persist a new work item and its initial checklist.
/// </summary>
public class WorkItemInitializeCommandHandler : ICommandHandler<WorkItemInitializeCommand, Result<WorkItemInitializeResult>>
{
    private readonly AnachronicleDbContext _dbContext;
    private readonly IPublisher _publisher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<WorkItemInitializeCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemInitializeCommandHandler"/> class.
    /// </summary>
    /// <param name="dbContext">The database context for persistence.</param>
    /// <param name="publisher">The mediator event publisher.</param>
    /// <param name="timeProvider">The clock provider used for UTC timestamps.</param>
    /// <param name="logger">The logger instance.</param>
    public WorkItemInitializeCommandHandler(
        AnachronicleDbContext dbContext,
        IPublisher publisher,
        TimeProvider timeProvider,
        ILogger<WorkItemInitializeCommandHandler> logger)
    {
        _dbContext = dbContext;
        _publisher = publisher;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// Handles the work item initialization command by persisting the work item record and its checklist items.
    /// </summary>
    /// <param name="command">The command containing work item initialization data.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A successful result containing the initialized work item details, or a failure if validation or parent lookup fails.</returns>
    public async ValueTask<Result<WorkItemInitializeResult>> Handle(
        WorkItemInitializeCommand command,
        CancellationToken cancellationToken)
    {
        if (!WorkItemInitializeCommandValidator.TryParseType(command.Type, out var workItemType))
        {
            return Error.Validation("WorkItem.InvalidType", $"Invalid work item type '{command.Type}'.");
        }

        int? parentId = null;
        if (!string.IsNullOrWhiteSpace(command.ParentWorkItemId))
        {
            if (!WorkItemIdParser.TryParse(command.ParentWorkItemId, out var parsedId))
            {
                return Error.Validation("WorkItem.InvalidParentId", $"Invalid parent work item identifier format '{command.ParentWorkItemId}'.");
            }

            var parentExists = await _dbContext.WorkItems.AnyAsync(w => w.Id == parsedId, cancellationToken);
            if (!parentExists)
            {
                _logger.WorkItemNotFound(command.ParentWorkItemId);
                return Error.NotFound("WorkItem.ParentNotFound", $"Parent work item '{command.ParentWorkItemId}' does not exist.");
            }

            parentId = parsedId;
        }

        var now = _timeProvider.GetUtcNow();
        var workItem = new WorkItem
        {
            Title = command.Title.Trim(),
            Objective = command.Objective.Trim(),
            Type = workItemType,
            Status = WorkItemStatus.Open,
            ContextSummary = string.IsNullOrWhiteSpace(command.Context) ? null : command.Context.Trim(),
            ParentWorkItemId = parentId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Todos = command.InitialTodos?
                .Where(todo => !string.IsNullOrWhiteSpace(todo))
                .Select(todo => new TodoItem
                {
                    Description = todo.Trim(),
                    IsCompleted = false,
                    CreatedAtUtc = now
                })
                .ToList() ?? []
        };

        _dbContext.WorkItems.Add(workItem);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _publisher.Publish(new WorkItemCreatedEvent(workItem.ToWorkItemDto(), now), cancellationToken);
        _logger.WorkItemInitialized(workItem.WorkItemId, workItem.Type.ToString(), workItem.Todos.Count);

        return new WorkItemInitializeResult(
            WorkItemId: workItem.WorkItemId,
            Title: workItem.Title,
            Type: workItem.Type.ToString(),
            Status: workItem.Status.ToString(),
            TodoCount: workItem.Todos.Count,
            CreatedAtUtc: workItem.CreatedAtUtc,
            Message: $"Work item {workItem.WorkItemId} successfully initialized with {workItem.Todos.Count} todos.");
    }
}
