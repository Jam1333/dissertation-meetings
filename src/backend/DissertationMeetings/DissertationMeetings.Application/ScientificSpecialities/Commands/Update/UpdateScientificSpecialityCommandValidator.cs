using FluentValidation;

namespace DissertationMeetings.Application.ScientificSpecialities.Commands.Update;

internal sealed class UpdateScientificSpecialityCommandValidator : AbstractValidator<UpdateScientificSpecialityCommand>
{
    public UpdateScientificSpecialityCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
