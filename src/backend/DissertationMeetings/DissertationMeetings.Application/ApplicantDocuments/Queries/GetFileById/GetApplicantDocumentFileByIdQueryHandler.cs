using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ApplicantDocuments.Mappings;
using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Queries.GetFileById;

internal sealed class GetApplicantDocumentFileByIdQueryHandler(
    IApplicantDocumentRepository applicantDocumentRepository) : IQueryHandler<GetApplicantDocumentFileByIdQuery, Result<FileResponse>>
{
    public async ValueTask<Result<FileResponse>> Handle(GetApplicantDocumentFileByIdQuery query, CancellationToken cancellationToken)
    {
        ApplicantDocument? applicantDocument = await applicantDocumentRepository.GetByIdAsync(query.Id, true);

        if (applicantDocument is null)
        {
            return ApplicantDocumentErrors.NotFound(query.Id);
        }

        return applicantDocument.MapToFileResponse();
    }
}
