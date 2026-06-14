using FluentValidation;

namespace DissertationMeetings.Application.Councils.Commands.UpdateInformation;

internal sealed class UpdateCouncilInformationCommandValidator : AbstractValidator<UpdateCouncilInformationCommand>
{
    public UpdateCouncilInformationCommandValidator()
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
