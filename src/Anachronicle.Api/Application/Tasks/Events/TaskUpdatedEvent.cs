using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Events;

/// <summary>
/// Domain event published when an existing task has been mutated in persistent storage.
/// </summary>
/// <param name="Task">The full task response DTO representing the updated task.</param>
/// <param name="OccurredAtUtc">The timestamp (UTC) when the update event occurred.</param>
public record TaskUpdatedEvent(
    TaskResponseDto Task,
    DateTimeOffset OccurredAtUtc
) : INotification;
