using Anachronicle.Api.Domain.Entities;
using Anachronicle.Api.Domain.Parsing;
using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;

/// <summary>
/// Validator for <see cref="TaskInitializeCommand"/> using FluentValidation.
/// </summary>
public class TaskInitializeCommandValidator : AbstractValidator<TaskInitializeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TaskInitializeCommandValidator"/> class.
    /// </summary>
    public TaskInitializeCommandValidator()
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
            .Must(type => string.IsNullOrWhiteSpace(type) ||
                          (Enum.TryParse<TaskRecordType>(type.Trim(), ignoreCase: true, out var parsed) && Enum.IsDefined(parsed)))
            .WithMessage(x => $"Invalid task type '{x.Type}'. Valid types are: Development, Analysis, General.");

        RuleFor(x => x.ParentTaskId)
            .Must(parentId => string.IsNullOrWhiteSpace(parentId) || TaskIdParser.TryParse(parentId, out _))
            .WithMessage(x => $"Invalid parent task identifier format '{x.ParentTaskId}'.");
    }
}
