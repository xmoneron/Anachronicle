using System.Text.Json.Serialization;

namespace Anachronicle.Contracts.WorkItems;

/// <summary>
/// Represents the primary category or intent of a work item.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum WorkItemType
{
    /// <summary>
    /// Code implementation, refactoring, or bug-fixing work item.
    /// </summary>
    Development,

    /// <summary>
    /// Research, technical investigation, or functional discovery work item.
    /// </summary>
    Analysis,

    /// <summary>
    /// General or uncategorized work item.
    /// </summary>
    General
}
