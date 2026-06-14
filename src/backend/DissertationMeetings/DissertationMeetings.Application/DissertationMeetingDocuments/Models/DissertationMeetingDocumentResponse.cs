namespace DissertationMeetings.Application.DissertationMeetingDocuments.Models;

public record DissertationMeetingDocumentResponse(
    Guid Id,
    string DocumentName,
    string FileName,
    Guid DissertationMeetingId,
    DateTime CreatedOnUtc,
    bool Irrelevant);
