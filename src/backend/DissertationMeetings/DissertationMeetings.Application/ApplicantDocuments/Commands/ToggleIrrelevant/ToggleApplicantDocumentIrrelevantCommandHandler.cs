using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.ToggleIrrelevant;

internal sealed class ToggleApplicantDocumentIrrelevantCommandHandler(
    IApplicantDocumentRepository applicantDocumentRepository) : ICommandHandler<ToggleApplicantDocumentIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleApplicantDocumentIrrelevantCommand command, CancellationToken cancellationToken)
    {
        ApplicantDocument? applicantDocument = await applicantDocumentRepository.GetByIdAsync(command.Id);

        if (applicantDocument is null)
        {
            return ApplicantDocumentErrors.NotFound(command.Id);
        }

        applicantDocument.ToggleIrrelevantFlag();

        await applicantDocumentRepository.UpdateAsync(applicantDocument);

        return Unit.Value;
    }
}
