using FluentValidation;

namespace DissertationMeetings.Application.Applicants.Commands.Create;

internal sealed class CreateApplicantCommandValidator : AbstractValidator<CreateApplicantCommand>
{
    public CreateApplicantCommandValidator()
    {
        RuleFor(c => c.Degree)
            .NotEmpty()
            .MaximumLength(100);
    }
}
