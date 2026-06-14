using FluentValidation;

namespace DissertationMeetings.Application.Councils.Commands.Create;

internal sealed class CreateCouncilCommandValidator : AbstractValidator<CreateCouncilCommand>
{
    public CreateCouncilCommandValidator()
    {
        RuleFor(c => c.Cipher)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(c => c.Address)
            .NotEmpty()
            .MaximumLength(200);
    }
}
