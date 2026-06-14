using FluentValidation;

namespace DissertationMeetings.Application.ScienceFields.Commands.Create;

internal sealed class CreateScienceFieldCommandValidator : AbstractValidator<CreateScienceFieldCommand>
{
    public CreateScienceFieldCommandValidator()
    {
        RuleFor(c => c.Cipher)
            .Matches("^[0-9.]*$").WithMessage("Cipher must consist only of numbers and dots")
            .NotEmpty();

        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
