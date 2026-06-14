using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetingDocuments.Models;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetAll;

public record GetAllDissertationMeetingDocumentsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    Guid? DissertationMeetingId, 
    bool IgnoreIrrelevant) : IQuery<PagedList<DissertationMeetingDocumentResponse>>;
