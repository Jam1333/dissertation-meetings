using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Experts.Models;
using Mediator;

namespace DissertationMeetings.Application.Experts.Queries.GetAll;

public record GetAllExpertsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    bool IncludeVoiceSample,
    bool IgnoreIrrelevant) : IQuery<PagedList<ExpertResponse>>;
