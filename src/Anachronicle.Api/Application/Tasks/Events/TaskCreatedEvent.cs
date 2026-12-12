using Anachronicle.Api.Application.Tasks.Queries.GetActiveTasks;
using Mediator;

namespace Anachronicle.Api.Application.Tasks.Events;

/// <summary>
/// Domain event published when a new task has been successfully persisted in storage.
/// </summary>
/// <param name="Task">The full task response DTO representing the newly created task.</param>
/// <param name="OccurredAtUtc">The timestamp (UTC) when the creation event occurred.</param>
public record TaskCreatedEvent(
    TaskResponseDto Task,
    DateTimeOffset OccurredAtUtc
) : INotification;
