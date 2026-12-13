using Anachronicle.Contracts.WorkItems;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Events;

/// <summary>
/// Domain event published when an existing work item has been mutated in persistent storage.
/// </summary>
/// <param name="WorkItem">The full work item DTO representing the updated work item.</param>
/// <param name="OccurredAtUtc">The timestamp (UTC) when the update event occurred.</param>
public record WorkItemUpdatedEvent(
    WorkItemDto WorkItem,
    DateTimeOffset OccurredAtUtc
) : INotification;
