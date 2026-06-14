using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.Delete;

internal sealed class DeleteApplicantDocumentCommandHandler(
    IApplicantDocumentRepository applicantDocumentRepository) : ICommandHandler<DeleteApplicantDocumentCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteApplicantDocumentCommand command, CancellationToken cancellationToken)
    {
        ApplicantDocument? applicantDocument = await applicantDocumentRepository.GetByIdAsync(command.Id);

        if (applicantDocument is null)
        {
            return ApplicantDocumentErrors.NotFound(command.Id);
        }

        await applicantDocumentRepository.DeleteAsync(applicantDocument);

        return Unit.Value;
    }
}
