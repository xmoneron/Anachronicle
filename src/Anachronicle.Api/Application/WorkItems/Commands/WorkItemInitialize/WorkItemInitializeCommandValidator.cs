using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;

/// <summary>
/// Validator for <see cref="WorkItemInitializeCommand"/> using FluentValidation.
/// </summary>
public class WorkItemInitializeCommandValidator : AbstractValidator<WorkItemInitializeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WorkItemInitializeCommandValidator"/> class.
    /// </summary>
    public WorkItemInitializeCommandValidator()
    {
        RuleFor(x => x.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Title is required and cannot be empty.");

        RuleFor(x => x.Objective)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Objective is required and cannot be empty.");

        RuleFor(x => x.Type)
            .Must(type => TryParseType(type, out _))
            .WithMessage(x => $"Invalid work item type '{x.Type}'. Valid types are: Development, Analysis, General.");

        RuleFor(x => x.ParentWorkItemId)
            .Must(parentId => string.IsNullOrWhiteSpace(parentId) || WorkItemIdParser.TryParse(parentId, out _))
            .WithMessage(x => $"Invalid parent work item identifier format '{x.ParentWorkItemId}'.");
    }

    internal static bool TryParseType(string? type, out WorkItemType parsed)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            parsed = WorkItemType.Development;
            return true;
        }

        var trimmed = type.Trim();
        return Enum.TryParse(trimmed, ignoreCase: true, out parsed) &&
               Enum.IsDefined(parsed) &&
               string.Equals(parsed.ToString(), trimmed, StringComparison.OrdinalIgnoreCase);
    }
}
