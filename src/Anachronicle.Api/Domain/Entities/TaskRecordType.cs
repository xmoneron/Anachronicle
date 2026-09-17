namespace Anachronicle.Api.Domain.Entities;

/// <summary>
/// Represents the primary category or intent of a task.
/// </summary>
public enum TaskRecordType
{
    /// <summary>
    /// Code implementation, refactoring, or bug-fixing task.
    /// </summary>
    Development,

    /// <summary>
    /// Research, technical investigation, or functional discovery task.
    /// </summary>
    Analysis,

    /// <summary>
    /// General or uncategorized task.
    /// </summary>
    General
}
