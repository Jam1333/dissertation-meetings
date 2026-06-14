using FluentValidation;

namespace DissertationMeetings.Application.Applicants.Commands.Update;

internal sealed class UpdateApplicantCommandValidator : AbstractValidator<UpdateApplicantCommand>
{
    public UpdateApplicantCommandValidator()
    {
        RuleFor(c => c.Degree)
            .NotEmpty()
            .MaximumLength(100);
    }
}
