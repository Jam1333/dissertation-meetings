using DissertationMeetings.Application.ApplicantDocuments.Mappings;
using DissertationMeetings.Application.ApplicantDocuments.Models;
using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Queries.GetById;

internal sealed class GetApplicantDocumentByIdQueryHandler(
    IApplicantDocumentRepository applicantDocumentRepository) : IQueryHandler<GetApplicantDocumentByIdQuery, Result<ApplicantDocumentResponse>>
{
    public async ValueTask<Result<ApplicantDocumentResponse>> Handle(GetApplicantDocumentByIdQuery query, CancellationToken cancellationToken)
    {
        ApplicantDocument? applicantDocument = await applicantDocumentRepository.GetByIdAsync(query.Id);

        if (applicantDocument is null)
        {
            return ApplicantDocumentErrors.NotFound(query.Id);
        }

        return applicantDocument.MapToResponse();
    }
}
