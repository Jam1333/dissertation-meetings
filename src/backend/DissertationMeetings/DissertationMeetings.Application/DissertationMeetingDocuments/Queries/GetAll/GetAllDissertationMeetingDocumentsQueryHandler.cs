using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetingDocuments.Mappings;
using DissertationMeetings.Application.DissertationMeetingDocuments.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetAll;

internal sealed class GetAllDissertationMeetingDocumentsQueryHandler(
    IDissertationMeetingDocumentRepository dissertationMeetingDocumentRepository) : IQueryHandler<GetAllDissertationMeetingDocumentsQuery, PagedList<DissertationMeetingDocumentResponse>>
{
    public async ValueTask<PagedList<DissertationMeetingDocumentResponse>> Handle(GetAllDissertationMeetingDocumentsQuery query, CancellationToken cancellationToken)
    {
        List<DissertationMeetingDocument> dissertationMeetingDocuments = await dissertationMeetingDocumentRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.SearchTerm,
            query.DissertationMeetingId,
            false,
            query.IgnoreIrrelevant);

        int totalCount = await dissertationMeetingDocumentRepository.GetCountAsync(
            query.SearchTerm, 
            query.DissertationMeetingId, 
            query.IgnoreIrrelevant);

        var dissertationMeetingDocumentsList = PagedList<DissertationMeetingDocumentResponse>.Create(
            query.Page,
            query.PageSize,
            totalCount,
            dissertationMeetingDocuments.Select(dmd => dmd.MapToResponse()));

        return dissertationMeetingDocumentsList;
    }
}
