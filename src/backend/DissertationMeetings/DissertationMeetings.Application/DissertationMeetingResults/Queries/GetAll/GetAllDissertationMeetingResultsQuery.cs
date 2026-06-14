using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetingResults.Models;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Queries.GetAll;

public record GetAllDissertationMeetingResultsQuery(
    int Page, 
    int PageSize, 
    bool IgnoreIrrelevant) : IQuery<PagedList<DissertationMeetingResultResponse>>;
