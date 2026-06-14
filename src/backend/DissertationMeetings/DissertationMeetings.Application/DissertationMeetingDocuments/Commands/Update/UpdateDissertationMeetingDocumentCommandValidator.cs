using FluentValidation;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Update;

internal sealed class UpdateDissertationMeetingDocumentCommandValidator : AbstractValidator<UpdateDissertationMeetingDocumentCommand>
{
    public UpdateDissertationMeetingDocumentCommandValidator()
    {
        RuleFor(c => c.DocumentName)
            .NotEmpty()
            .MaximumLength(200);
    }
}
