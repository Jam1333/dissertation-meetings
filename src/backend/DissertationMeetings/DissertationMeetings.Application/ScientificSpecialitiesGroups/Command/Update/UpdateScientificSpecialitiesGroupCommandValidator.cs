using FluentValidation;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Update;

internal sealed class UpdateScientificSpecialitiesGroupCommandValidator : AbstractValidator<UpdateScientificSpecialitiesGroupCommand>
{
    public UpdateScientificSpecialitiesGroupCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
