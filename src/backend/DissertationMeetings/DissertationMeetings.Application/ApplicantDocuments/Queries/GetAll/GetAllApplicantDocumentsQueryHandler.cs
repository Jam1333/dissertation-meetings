using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ApplicantDocuments.Mappings;
using DissertationMeetings.Application.ApplicantDocuments.Models;
using DissertationMeetings.Domain.Entities.Applicants;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Queries.GetAll;

internal sealed class GetAllApplicantDocumentsQueryHandler(
    IApplicantDocumentRepository applicantDocumentRepository) : IQueryHandler<GetAllApplicantDocumentsQuery, PagedList<ApplicantDocumentResponse>>
{
    public async ValueTask<PagedList<ApplicantDocumentResponse>> Handle(GetAllApplicantDocumentsQuery query, CancellationToken cancellationToken)
    {
        List<ApplicantDocument> applicantDocuments = await applicantDocumentRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.SearchTerm,
            query.ApplicantId,
            false,
            query.IgnoreIrrelevant);

        int totalCount = await applicantDocumentRepository.GetCountAsync(
            query.SearchTerm,
            query.ApplicantId,
            query.IgnoreIrrelevant);

        var applicantDocumentsList = PagedList<ApplicantDocumentResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            applicantDocuments.Select(ad => ad.MapToResponse()));

        return applicantDocumentsList;
    }
}
