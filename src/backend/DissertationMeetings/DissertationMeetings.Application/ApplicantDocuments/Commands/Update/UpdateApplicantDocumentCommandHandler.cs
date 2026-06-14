using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.Update;

internal sealed class UpdateApplicantDocumentCommandHandler(
    IApplicantDocumentRepository applicantDocumentRepository) : ICommandHandler<UpdateApplicantDocumentCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateApplicantDocumentCommand command, CancellationToken cancellationToken)
    {
        ApplicantDocument? applicantDocument = await applicantDocumentRepository.GetByIdAsync(command.Id);

        if (applicantDocument is null)
        {
            return ApplicantDocumentErrors.NotFound(command.Id);
        }

        applicantDocument.UpdateDocumentName(command.DocumentName);

        await applicantDocumentRepository.UpdateAsync(applicantDocument);

        return Unit.Value;
    }
}
