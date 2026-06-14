using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ApplicantDocuments.Models;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Queries.GetAll;

public record GetAllApplicantDocumentsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    Guid? ApplicantId, 
    bool IgnoreIrrelevant) : IQuery<PagedList<ApplicantDocumentResponse>>;
