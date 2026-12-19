using Anachronicle.Contracts.WorkItems;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Anachronicle.Dashboard.Components.WorkItems;

/// <summary>
/// Read-only modal displaying the full context, checklist, activity notes, and relationships of a work item.
/// </summary>
public partial class WorkItemDetailModal
{
    private ElementReference _dialogRef;
    private bool _wasOpen;

    /// <summary>
    /// Gets or sets a value indicating whether the modal is currently visible.
    /// </summary>
    [Parameter]
    public bool IsOpen { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the work item detail payload is currently loading.
    /// </summary>
    [Parameter]
    public bool IsLoading { get; set; }

    /// <summary>
    /// Gets or sets an optional error message when fetching work item details failed.
    /// </summary>
    [Parameter]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the detailed work item DTO to display.
    /// </summary>
    [Parameter]
    public WorkItemDetailDto? WorkItem { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked when the user requests to close the modal.
    /// </summary>
    [Parameter]
    public EventCallback OnClose { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked when the user clicks a parent or sub-item reference.
    /// </summary>
    [Parameter]
    public EventCallback<string> OnSelectWorkItem { get; set; }

    /// <summary>
    /// Gets or sets the chronological activity notes displayed in read-only mode.
    /// </summary>
    [Parameter]
    public IReadOnlyList<WorkItemNoteDto> Notes { get; set; } = [];

    /// <summary>
    /// Gets or sets the total number of notes available for the work item.
    /// </summary>
    [Parameter]
    public int NotesTotalCount { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether older notes can be loaded.
    /// </summary>
    [Parameter]
    public bool HasMoreNotes { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether older notes are currently being loaded.
    /// </summary>
    [Parameter]
    public bool IsLoadingMoreNotes { get; set; }

    /// <summary>
    /// Gets or sets an optional error message when loading notes failed.
    /// </summary>
    [Parameter]
    public string? NotesErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the callback invoked when the user requests older activity notes.
    /// </summary>
    [Parameter]
    public EventCallback OnLoadMoreNotes { get; set; }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (IsOpen && !_wasOpen)
        {
            _wasOpen = true;
            await _dialogRef.FocusAsync();
        }
        else if (!IsOpen && _wasOpen)
        {
            _wasOpen = false;
        }
    }

    private Task CloseAsync() => OnClose.InvokeAsync();

    private Task SelectWorkItemAsync(string workItemId) => OnSelectWorkItem.InvokeAsync(workItemId);

    private Task HandleKeyDownAsync(KeyboardEventArgs args) =>
        args.Key == "Escape" ? CloseAsync() : Task.CompletedTask;
}
