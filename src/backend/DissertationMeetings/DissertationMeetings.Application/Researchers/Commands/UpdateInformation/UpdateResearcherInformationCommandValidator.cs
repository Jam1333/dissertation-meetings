using FluentValidation;

namespace DissertationMeetings.Application.Researchers.Commands.UpdateInformation;

internal sealed class UpdateResearcherInformationCommandValidator : AbstractValidator<UpdateResearcherInformationCommand>
{
    public UpdateResearcherInformationCommandValidator()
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
