using Anachronicle.Api.Domain.Parsing;
using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Validation;

internal static class TaskValidationRules
{
    public static IRuleBuilderOptions<T, string> MustBeValidTaskId<T>(this IRuleBuilderInitial<T, string> ruleBuilder) =>
        ruleBuilder
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Task identifier is required and cannot be empty.")
            .Must(id => TaskIdParser.TryParse(id, out _))
            .WithMessage((_, id) => $"Invalid task identifier format '{id}'. Expected formats such as 'TSK-1', '#1', or '1'.");
}
