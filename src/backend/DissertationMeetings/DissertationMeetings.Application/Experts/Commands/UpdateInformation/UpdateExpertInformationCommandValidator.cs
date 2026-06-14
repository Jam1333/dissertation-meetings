using FluentValidation;

namespace DissertationMeetings.Application.Experts.Commands.UpdateInformation;

internal sealed class UpdateExpertInformationCommandValidator : AbstractValidator<UpdateExpertInformationCommand>
{
    public UpdateExpertInformationCommandValidator()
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
    }
}
