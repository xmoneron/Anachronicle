using System.Linq.Expressions;
using Anachronicle.Api.Application.WorkItems.Mapping;
using Anachronicle.Api.Domain.Entities;
using Anachronicle.Contracts.WorkItems;
using DomainWorkItemStatus = Anachronicle.Api.Domain.Entities.WorkItemStatus;
using DomainWorkItemType = Anachronicle.Api.Domain.Entities.WorkItemType;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemById;

internal static class WorkItemDetailProjections
{
    internal sealed record WorkItemReferenceProjection(
        string WorkItemId,
        string Title,
        DomainWorkItemStatus Status);

    internal sealed record WorkItemDetailProjection(
        string WorkItemId,
        string Title,
        string Objective,
        DomainWorkItemType Type,
        DomainWorkItemStatus Status,
        string? ContextSummary,
        WorkItemReferenceProjection? ParentWorkItem,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset UpdatedAtUtc,
        DateTimeOffset? CompletedAtUtc,
        IReadOnlyList<TodoItemDto> Todos,
        IReadOnlyList<WorkItemReferenceProjection> SubWorkItems,
        int NotesCount);

    public static readonly Expression<Func<WorkItem, WorkItemDetailProjection>> ToProjection = workItem => new WorkItemDetailProjection(
        "WRK-" + workItem.Id,
        workItem.Title,
        workItem.Objective,
        workItem.Type,
        workItem.Status,
        workItem.ContextSummary,
        workItem.ParentWorkItem == null
            ? null
            : new WorkItemReferenceProjection(
                "WRK-" + workItem.ParentWorkItem.Id,
                workItem.ParentWorkItem.Title,
                workItem.ParentWorkItem.Status),
        workItem.CreatedAtUtc,
        workItem.UpdatedAtUtc,
        workItem.CompletedAtUtc,
        workItem.Todos
            .OrderBy(td => td.Id)
            .Select(td => new TodoItemDto(
                td.Id,
                td.Description,
                td.IsCompleted,
                td.CreatedAtUtc,
                td.CompletedAtUtc))
            .ToList(),
        workItem.SubWorkItems
            .OrderBy(st => st.Id)
            .Select(st => new WorkItemReferenceProjection(
                "WRK-" + st.Id,
                st.Title,
                st.Status))
            .ToList(),
        workItem.Notes.Count);

    public static WorkItemDetailDto ToContract(this WorkItemDetailProjection projection) => new(
        WorkItemId: projection.WorkItemId,
        Title: projection.Title,
        Objective: projection.Objective,
        Type: projection.Type.ToContract(),
        Status: projection.Status.ToContract(),
        ContextSummary: projection.ContextSummary,
        ParentWorkItem: projection.ParentWorkItem?.ToContract(),
        CreatedAtUtc: projection.CreatedAtUtc,
        UpdatedAtUtc: projection.UpdatedAtUtc,
        CompletedAtUtc: projection.CompletedAtUtc,
        Todos: projection.Todos,
        SubWorkItems: projection.SubWorkItems
            .Select(ToContract)
            .ToList(),
        NotesCount: projection.NotesCount);

    private static WorkItemReferenceDto ToContract(this WorkItemReferenceProjection reference) => new(
        reference.WorkItemId,
        reference.Title,
        reference.Status.ToContract());
}
