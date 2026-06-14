using FluentValidation;

namespace DissertationMeetings.Application.ScienceFields.Commands.Update;

internal sealed class UpdateScienceFieldCommandValidator : AbstractValidator<UpdateScienceFieldCommand>
{
    public UpdateScienceFieldCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
