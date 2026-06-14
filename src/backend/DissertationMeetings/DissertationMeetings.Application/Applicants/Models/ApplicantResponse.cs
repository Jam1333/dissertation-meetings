using DissertationMeetings.Application.ApplicantDocuments.Models;
using DissertationMeetings.Application.Researchers.Models;

namespace DissertationMeetings.Application.Applicants.Models;

public record ApplicantResponse(
    Guid Id, 
    string Degree, 
    Guid ResearcherId, 
    ResearcherResponse? Researcher,
    IEnumerable<ApplicantDocumentResponse> ApplicantDocuments,
    DateTime CreatedOnUtc,
    bool Irrelevant);
