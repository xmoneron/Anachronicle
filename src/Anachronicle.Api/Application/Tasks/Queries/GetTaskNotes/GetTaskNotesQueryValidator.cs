using FluentValidation;

namespace Anachronicle.Api.Application.Tasks.Queries.GetTaskNotes;

/// <summary>
/// Validator for <see cref="GetTaskNotesQuery"/>.
/// </summary>
public class GetTaskNotesQueryValidator : AbstractValidator<GetTaskNotesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetTaskNotesQueryValidator"/> class.
    /// </summary>
    public GetTaskNotesQueryValidator()
    {
    }
}
