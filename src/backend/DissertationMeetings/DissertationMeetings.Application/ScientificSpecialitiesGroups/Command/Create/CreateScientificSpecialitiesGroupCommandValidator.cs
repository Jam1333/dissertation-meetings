using FluentValidation;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Create;

internal sealed class CreateScientificSpecialitiesGroupCommandValidator 
    : AbstractValidator<CreateScientificSpecialitiesGroupCommand>
{
    public CreateScientificSpecialitiesGroupCommandValidator()
    {
        RuleFor(c => c.Cipher)
            .Matches("^[0-9.]*$").WithMessage("Cipher must consist only of numbers and dots")
            .NotEmpty();

        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
