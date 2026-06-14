using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Applicants.Models;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Queries.GetAll;

public record GetAllApplicantsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    Guid? ResearcherId, 
    bool IncludeApplicantDocuments,
    bool IgnoreIrrelevant) : IQuery<PagedList<ApplicantResponse>>;
