using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetingDocuments.Mappings;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetFileById;

internal sealed class GetDissertationMeetingFileByIdQueryHandler(
    IDissertationMeetingDocumentRepository dissertationMeetingDocumentRepository) : IQueryHandler<GetDissertationMeetingDocumentFileByIdQuery, Result<FileResponse>>
{
    public async ValueTask<Result<FileResponse>> Handle(GetDissertationMeetingDocumentFileByIdQuery query, CancellationToken cancellationToken)
    {
        DissertationMeetingDocument? dissertationMeetingDocument = await dissertationMeetingDocumentRepository.GetByIdAsync(query.Id, true);

        if (dissertationMeetingDocument is null)
        {
            return DissertationMeetingDocumentErrors.NotFound(query.Id);
        }

        return dissertationMeetingDocument.MapToFileResponse();
    }
}
