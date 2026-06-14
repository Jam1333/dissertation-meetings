using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ExpertVoiceSamples.Models;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Queries.GetAll;

public record GetAllExpertVoiceSamplesQuery(
    int Page, 
    int PageSize,
    Guid? ExpertId,
    bool IgnoreIrrelevant) : IQuery<PagedList<ExpertVoiceSampleResponse>>;
