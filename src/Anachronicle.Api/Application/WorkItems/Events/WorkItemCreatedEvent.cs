using Anachronicle.Contracts.WorkItems;
using Mediator;

namespace Anachronicle.Api.Application.WorkItems.Events;

/// <summary>
/// Domain event published when a new work item has been successfully persisted in storage.
/// </summary>
/// <param name="WorkItem">The full work item DTO representing the newly created work item.</param>
/// <param name="OccurredAtUtc">The timestamp (UTC) when the creation event occurred.</param>
public record WorkItemCreatedEvent(
    WorkItemDto WorkItem,
    DateTimeOffset OccurredAtUtc
) : INotification;
