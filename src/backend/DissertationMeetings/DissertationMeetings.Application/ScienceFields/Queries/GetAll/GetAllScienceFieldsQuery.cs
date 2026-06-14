using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScienceFields.Models;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Queries.GetAll;

public record GetAllScienceFieldsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    bool IncludeScientificSpecialitiesGroups,
    bool IgnoreIrrelevant) : IQuery<PagedList<ScienceFieldResponse>>;
