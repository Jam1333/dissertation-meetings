using FluentValidation;

namespace DissertationMeetings.Application.Experts.Commands.UpdateContact;

internal sealed class UpdateExpertContactCommandValidator : AbstractValidator<UpdateExpertContactCommand>
{
    public UpdateExpertContactCommandValidator()
    {
        RuleFor(c => c.PhoneNumber)
            .MaximumLength(12)
            .Matches("^[0-9+]*$").WithMessage("The number must consist only of numbers and plus signs");

        RuleFor(c => c.Address)
            .MaximumLength(200);
    }
}
