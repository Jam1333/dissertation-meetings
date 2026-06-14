using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ApplicantDocuments.Models;
using DissertationMeetings.Domain.Entities.Applicants;

namespace DissertationMeetings.Application.ApplicantDocuments.Mappings;

internal static class ApplicantDocumentMappingExtensions
{
    public static ApplicantDocumentResponse MapToResponse(this ApplicantDocument applicantDocument)
    {
        return new ApplicantDocumentResponse(
            applicantDocument.Id,
            applicantDocument.DocumentName,
            applicantDocument.FileName,
            applicantDocument.ApplicantId,
            applicantDocument.CreatedOnUtc,
            applicantDocument.Irrelevant);
    }

    public static FileResponse MapToFileResponse(this ApplicantDocument applicantDocument)
    {
        return new FileResponse(
            applicantDocument.FileName,
            applicantDocument.FileContent);
    }
}
