using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Researchers.Models;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Queries.GetAll;

public record GetAllResearchersQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    bool IncludeVoiceSample,
    bool IgnoreIrrelevant) : IQuery<PagedList<ResearcherResponse>>;
