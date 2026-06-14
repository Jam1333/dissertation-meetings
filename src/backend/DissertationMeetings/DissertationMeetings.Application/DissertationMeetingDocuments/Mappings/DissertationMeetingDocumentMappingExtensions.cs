using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetingDocuments.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Mappings;

internal static class DissertationMeetingDocumentMappingExtensions
{
    public static DissertationMeetingDocumentResponse MapToResponse(this DissertationMeetingDocument dissertationMeetingDocument)
    {
        return new DissertationMeetingDocumentResponse(
            dissertationMeetingDocument.Id,
            dissertationMeetingDocument.DocumentName,
            dissertationMeetingDocument.FileName,
            dissertationMeetingDocument.DissertationMeetingId,
            dissertationMeetingDocument.CreatedOnUtc,
            dissertationMeetingDocument.Irrelevant);
    }

    public static FileResponse MapToFileResponse(this DissertationMeetingDocument dissertationMeetingDocument)
    {
        return new FileResponse(
            dissertationMeetingDocument.FileName,
            dissertationMeetingDocument.FileContent);
    }
}
