using FluentValidation;

namespace DissertationMeetings.Application.Researchers.Commands.UpdateContact;

internal sealed class UpdateResearcherContactCommandValidator : AbstractValidator<UpdateResearcherContactCommand>
{
    public UpdateResearcherContactCommandValidator()
    {
        RuleFor(c => c.PhoneNumber)
            .MaximumLength(12)
            .Matches("^[0-9+]*$").WithMessage("Phone number must consist only of numbers and plus signs");

        RuleFor(c => c.Address)
            .MaximumLength(200);
    }
}
