namespace Anachronicle.Api.Domain.Entities;

/// <summary>
/// Represents the execution status and lifecycle state of a task.
/// </summary>
public enum TaskRecordStatus
{
    /// <summary>
    /// The task is initialized and awaiting execution.
    /// </summary>
    Open,

    /// <summary>
    /// The task is actively being executed.
    /// </summary>
    InProgress,

    /// <summary>
    /// The task execution is temporarily suspended.
    /// </summary>
    Paused,

    /// <summary>
    /// The task has been completed and its Definition of Done satisfied.
    /// </summary>
    Completed,

    /// <summary>
    /// The task cannot progress due to an external impediment or dependency.
    /// </summary>
    Blocked
}
