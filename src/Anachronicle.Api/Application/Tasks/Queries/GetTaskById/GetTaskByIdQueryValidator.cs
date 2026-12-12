using Anachronicle.Api.Domain.Parsing;
using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskById;

/// <summary>
/// Validator for <see cref="GetTaskByIdQuery"/> using FluentValidation.
/// </summary>
public class GetTaskByIdQueryValidator : AbstractValidator<GetTaskByIdQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetTaskByIdQueryValidator"/> class.
    /// </summary>
    public GetTaskByIdQueryValidator()
    {
        RuleFor(x => x.TaskId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Task identifier is required and cannot be empty.")
            .Must(id => TaskIdParser.TryParse(id, out _))
            .WithMessage(x => $"Invalid task identifier format '{x.TaskId}'. Expected formats such as 'TSK-1', '#1', or '1'.");
    }
}
