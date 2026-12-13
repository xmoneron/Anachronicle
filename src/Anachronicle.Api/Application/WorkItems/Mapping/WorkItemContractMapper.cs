using Anachronicle.Api.Domain.Entities;
using Anachronicle.Contracts.WorkItems;
using ContractWorkItemStatus = Anachronicle.Contracts.WorkItems.WorkItemStatus;
using ContractWorkItemType = Anachronicle.Contracts.WorkItems.WorkItemType;
using DomainWorkItemStatus = Anachronicle.Api.Domain.Entities.WorkItemStatus;
using DomainWorkItemType = Anachronicle.Api.Domain.Entities.WorkItemType;

namespace Anachronicle.Api.Application.WorkItems.Mapping;

internal static class WorkItemContractMapper
{
    public static ContractWorkItemStatus ToContract(this DomainWorkItemStatus status) => status switch
    {
        DomainWorkItemStatus.Open => ContractWorkItemStatus.Open,
        DomainWorkItemStatus.InProgress => ContractWorkItemStatus.InProgress,
        DomainWorkItemStatus.Paused => ContractWorkItemStatus.Paused,
        DomainWorkItemStatus.Completed => ContractWorkItemStatus.Completed,
        DomainWorkItemStatus.Blocked => ContractWorkItemStatus.Blocked,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };

    public static ContractWorkItemType ToContract(this DomainWorkItemType type) => type switch
    {
        DomainWorkItemType.Development => ContractWorkItemType.Development,
        DomainWorkItemType.Analysis => ContractWorkItemType.Analysis,
        DomainWorkItemType.General => ContractWorkItemType.General,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };

    public static DomainWorkItemStatus ToDomain(this ContractWorkItemStatus status) => status switch
    {
        ContractWorkItemStatus.Open => DomainWorkItemStatus.Open,
        ContractWorkItemStatus.InProgress => DomainWorkItemStatus.InProgress,
        ContractWorkItemStatus.Paused => DomainWorkItemStatus.Paused,
        ContractWorkItemStatus.Completed => DomainWorkItemStatus.Completed,
        ContractWorkItemStatus.Blocked => DomainWorkItemStatus.Blocked,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };

    public static DomainWorkItemType ToDomain(this ContractWorkItemType type) => type switch
    {
        ContractWorkItemType.Development => DomainWorkItemType.Development,
        ContractWorkItemType.Analysis => DomainWorkItemType.Analysis,
        ContractWorkItemType.General => DomainWorkItemType.General,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };

    public static WorkItemDto ToWorkItemDto(this WorkItem workItem) => new(
        WorkItemId: workItem.WorkItemId,
        Title: workItem.Title,
        Objective: workItem.Objective,
        Type: workItem.Type.ToContract(),
        Status: workItem.Status.ToContract(),
        ContextSummary: workItem.ContextSummary,
        ParentWorkItemId: workItem.ParentWorkItemId.HasValue ? $"WRK-{workItem.ParentWorkItemId.Value}" : null,
        CreatedAtUtc: workItem.CreatedAtUtc,
        UpdatedAtUtc: workItem.UpdatedAtUtc,
        Todos: workItem.Todos
            .OrderBy(t => t.Id)
            .Select(t => new TodoItemDto(
                Id: t.Id,
                Description: t.Description,
                IsCompleted: t.IsCompleted,
                CreatedAtUtc: t.CreatedAtUtc,
                CompletedAtUtc: t.CompletedAtUtc))
            .ToList());
}
