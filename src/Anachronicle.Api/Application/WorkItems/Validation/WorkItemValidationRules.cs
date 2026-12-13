using Anachronicle.Api.Domain.Parsing;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Validation;

internal static class WorkItemValidationRules
{
    public static IRuleBuilderOptions<T, string> MustBeValidWorkItemId<T>(this IRuleBuilderInitial<T, string> ruleBuilder) =>
        ruleBuilder
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Work item identifier is required and cannot be empty.")
            .Must(id => WorkItemIdParser.TryParse(id, out _))
            .WithMessage((_, id) => $"Invalid work item identifier format '{id}'. Expected formats such as 'WRK-1', '#1', or '1'.");
}
