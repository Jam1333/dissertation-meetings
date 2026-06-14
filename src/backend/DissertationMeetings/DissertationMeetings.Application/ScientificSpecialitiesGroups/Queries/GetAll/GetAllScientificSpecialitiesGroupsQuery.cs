using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Queries.GetAll;

public record GetAllScientificSpecialitiesGroupsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    Guid? ScienceFieldId,
    bool IncludeScientificSpecialities,
    bool IgnoreIrrelevant) : IQuery<PagedList<ScientificSpecialitiesGroupResponse>>;
