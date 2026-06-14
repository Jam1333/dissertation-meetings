using FluentValidation;

namespace DissertationMeetings.Application.Experts.Commands.Create;

internal sealed class CreateExpertCommandValidator : AbstractValidator<CreateExpertCommand>
{
    public CreateExpertCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.Surname)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.Patronymic)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.Degree)
            .MaximumLength(100);

        RuleFor(c => c.PhoneNumber)
            .MaximumLength(12)
            .Matches("^[0-9+]*$").WithMessage("Phone number must consist only of numbers and plus signs");

        RuleFor(c => c.Address)
            .MaximumLength(200);
    }
}
