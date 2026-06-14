using FluentValidation;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.Create;

internal sealed class CreateApplicantDocumentCommandValidator : AbstractValidator<CreateApplicantDocumentCommand>
{
    public CreateApplicantDocumentCommandValidator()
    {
        RuleFor(c => c.DocumentName)
            .NotEmpty()
            .MaximumLength(200);
    }
}
