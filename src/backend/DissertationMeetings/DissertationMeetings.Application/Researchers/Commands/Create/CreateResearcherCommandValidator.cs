using FluentValidation;

namespace DissertationMeetings.Application.Researchers.Commands.Create;

internal sealed class CreateResearcherCommandValidator : AbstractValidator<CreateResearcherCommand>
{
    public CreateResearcherCommandValidator()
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

        RuleFor(c => c.PhoneNumber)
            .MaximumLength(12)
            .Matches("^[0-9+]*$").WithMessage("Phone number must consist only of numbers and plus signs");

        RuleFor(c => c.Address)
            .MaximumLength(200);
    }
}
