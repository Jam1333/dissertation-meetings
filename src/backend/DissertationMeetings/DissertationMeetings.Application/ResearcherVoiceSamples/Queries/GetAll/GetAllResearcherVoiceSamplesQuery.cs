using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ResearcherVoiceSamples.Models;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Queries.GetAll;

public record GetAllResearcherVoiceSamplesQuery(
    int Page, 
    int PageSize, 
    Guid? ResearcherId,
    bool IgnoreIrrelevant) : IQuery<PagedList<ResearcherVoiceSampleResponse>>;
