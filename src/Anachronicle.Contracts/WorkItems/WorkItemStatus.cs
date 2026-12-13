using System.Text.Json.Serialization;

namespace Anachronicle.Contracts.WorkItems;

/// <summary>
/// Represents the execution status and lifecycle state of a work item.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum WorkItemStatus
{
    /// <summary>
    /// The work item is initialized and awaiting execution.
    /// </summary>
    Open,

    /// <summary>
    /// The work item is actively being executed.
    /// </summary>
    InProgress,

    /// <summary>
    /// The work item execution is temporarily suspended.
    /// </summary>
    Paused,

    /// <summary>
    /// The work item has been completed and its Definition of Done satisfied.
    /// </summary>
    Completed,

    /// <summary>
    /// The work item cannot progress due to an external impediment or dependency.
    /// </summary>
    Blocked
}
