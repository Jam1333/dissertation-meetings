using DissertationMeetings.Application.DissertationMeetingDocuments.Mappings;
using DissertationMeetings.Application.DissertationMeetingDocuments.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetById;

internal sealed class GetDissertationMeetingDocumentByIdQueryHandler(
    IDissertationMeetingDocumentRepository dissertationMeetingDocumentRepository) : IQueryHandler<GetDissertationMeetingDocumentByIdQuery, Result<DissertationMeetingDocumentResponse>>
{
    public async ValueTask<Result<DissertationMeetingDocumentResponse>> Handle(GetDissertationMeetingDocumentByIdQuery query, CancellationToken cancellationToken)
    {
        DissertationMeetingDocument? dissertationMeetingDocument = await dissertationMeetingDocumentRepository.GetByIdAsync(query.Id);

        if (dissertationMeetingDocument is null)
        {
            return DissertationMeetingDocumentErrors.NotFound(query.Id);
        }

        return dissertationMeetingDocument.MapToResponse();
    }
}
