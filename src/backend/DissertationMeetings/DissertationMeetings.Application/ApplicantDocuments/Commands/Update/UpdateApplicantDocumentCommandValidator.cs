using FluentValidation;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.Update;

internal sealed class UpdateApplicantDocumentCommandValidator : AbstractValidator<UpdateApplicantDocumentCommand>
{
    public UpdateApplicantDocumentCommandValidator()
    {
        RuleFor(c => c.DocumentName)
            .NotEmpty()
            .MaximumLength(200);
    }
}
