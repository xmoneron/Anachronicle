using Anachronicle.Api.Application.WorkItems.Validation;
using Anachronicle.Api.Domain.Entities;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Commands.UpdateWorkItemStatus;

/// <summary>
/// Validator for <see cref="UpdateWorkItemStatusCommand"/>.
/// </summary>
public class UpdateWorkItemStatusCommandValidator : AbstractValidator<UpdateWorkItemStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWorkItemStatusCommandValidator"/> class.
    /// </summary>
    public UpdateWorkItemStatusCommandValidator()
    {
        RuleFor(x => x.WorkItemId).MustBeValidWorkItemId();

        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Status is required and cannot be empty.")
            .Must(status => TryParseStatus(status, out _))
            .WithMessage(x => $"Invalid work item status '{x.Status}'. Valid statuses are: Open, InProgress, Paused, Blocked, Completed.");
    }

    internal static bool TryParseStatus(string? status, out WorkItemStatus parsed)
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
