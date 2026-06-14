using FluentValidation;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Create;

internal sealed class CreateDissertationMeetingDocumentCommandValidator : AbstractValidator<CreateDissertationMeetingDocumentCommand>
{
    public CreateDissertationMeetingDocumentCommandValidator()
    {
        RuleFor(c => c.DocumentName)
            .NotEmpty()
            .MaximumLength(200);
    }
}
