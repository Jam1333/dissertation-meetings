using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Councils.Models;
using Mediator;

namespace DissertationMeetings.Application.Councils.Queries.GetAll;

public record GetAllCouncilsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm,
    bool IgnoreIrrelevant) : IQuery<PagedList<CouncilResponse>>;
