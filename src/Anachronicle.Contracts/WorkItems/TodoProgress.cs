namespace Anachronicle.Contracts.WorkItems;

/// <summary>
/// Represents computed checklist completion progress for a collection of todo items.
/// </summary>
/// <param name="CompletedCount">The number of completed checklist items.</param>
/// <param name="TotalCount">The total number of checklist items.</param>
/// <param name="Percentage">The rounded completion percentage from 0 to 100.</param>
public readonly record struct TodoProgress(
    int CompletedCount,
    int TotalCount,
    int Percentage);

/// <summary>
/// Extension methods for computing checklist progress on <see cref="TodoItemDto"/> collections.
/// </summary>
public static class TodoProgressExtensions
{
    /// <summary>
    /// Computes the completion counts and percentage for the given checklist items.
    /// </summary>
    /// <param name="todos">The collection of checklist items.</param>
    /// <returns>A <see cref="TodoProgress"/> summary for the checklist.</returns>
    public static TodoProgress GetProgress(this IReadOnlyList<TodoItemDto> todos)
    {
        ArgumentNullException.ThrowIfNull(todos);

        if (todos.Count == 0)
        {
            return new TodoProgress(0, 0, 0);
        }

        var completedCount = todos.Count(t => t.IsCompleted);
        var percentage = (int)Math.Round((double)completedCount / todos.Count * 100);
        return new TodoProgress(completedCount, todos.Count, percentage);
    }
}
