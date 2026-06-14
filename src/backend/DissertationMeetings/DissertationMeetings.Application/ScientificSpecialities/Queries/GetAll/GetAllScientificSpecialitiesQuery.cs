using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScientificSpecialities.Models;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Queries.GetAll;

public record GetAllScientificSpecialitiesQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm,
    Guid? ScientificSpecialitiesGroupId,
    bool IncludeSpecialityScienceBranches,
    bool IgnoreIrrelevant) : IQuery<PagedList<ScientificSpecialityResponse>>;
