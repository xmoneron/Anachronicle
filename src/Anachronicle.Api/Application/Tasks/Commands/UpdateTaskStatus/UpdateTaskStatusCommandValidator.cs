using Anachronicle.Api.Application.Tasks.Validation;
using Anachronicle.Api.Domain.Entities;
using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Commands.UpdateTaskStatus;

/// <summary>
/// Validator for <see cref="UpdateTaskStatusCommand"/>.
/// </summary>
public class UpdateTaskStatusCommandValidator : AbstractValidator<UpdateTaskStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTaskStatusCommandValidator"/> class.
    /// </summary>
    public UpdateTaskStatusCommandValidator()
    {
        RuleFor(x => x.TaskId).MustBeValidTaskId();

        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Status is required and cannot be empty.")
            .Must(status => TryParseStatus(status, out _))
            .WithMessage(x => $"Invalid task status '{x.Status}'. Valid statuses are: Open, InProgress, Paused, Blocked, Completed.");
    }

    internal static bool TryParseStatus(string? status, out TaskRecordStatus parsed)
    {
        parsed = default;
        if (string.IsNullOrWhiteSpace(status))
        {
            return false;
        }

        var trimmed = status.Trim();
        return Enum.TryParse(trimmed, ignoreCase: true, out parsed) &&
               Enum.IsDefined(parsed) &&
               string.Equals(parsed.ToString(), trimmed, StringComparison.OrdinalIgnoreCase);
    }
}
