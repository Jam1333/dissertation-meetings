namespace DissertationMeetings.Application.ApplicantDocuments.Models;

public record ApplicantDocumentResponse(
    Guid Id, 
    string DocumentName, 
    string FileName,
    Guid ApplicantId,
    DateTime CreatedOnUtc,
    bool Irrelevant);
