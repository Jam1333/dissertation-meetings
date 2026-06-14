using FluentValidation;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.Create;

internal sealed class CreateScientificSpecialityCommandValidator : AbstractValidator<CreateScientificSpecialityCommand>
{
    public CreateScientificSpecialityCommandValidator()
    {
        RuleFor(c => c.Cipher)
            .Matches("^[0-9.]*$").WithMessage("Cipher must consist only of numbers and dots")
            .NotEmpty();

        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
