using Anachronicle.Api.Application.WorkItems.Validation;
using FluentValidation;

namespace Anachronicle.Api.Application.WorkItems.Queries.GetWorkItemNotes;

/// <summary>
/// Validator for <see cref="GetWorkItemNotesQuery"/>.
/// </summary>
public class GetWorkItemNotesQueryValidator : AbstractValidator<GetWorkItemNotesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetWorkItemNotesQueryValidator"/> class.
    /// </summary>
    public GetWorkItemNotesQueryValidator()
    {
        RuleFor(x => x.WorkItemId).MustBeValidWorkItemId();

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, 100)
            .When(x => x.Limit.HasValue)
            .WithMessage("Limit must be between 1 and 100.");

        RuleFor(x => x.Offset)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Offset.HasValue)
            .WithMessage("Offset must be greater than or equal to 0.");

        RuleFor(x => x.Offset)
            .Must((query, offset) => !offset.HasValue || offset.Value == 0 || query.Limit.HasValue)
            .WithMessage("Offset greater than 0 requires specifying a limit.");
    }
}
