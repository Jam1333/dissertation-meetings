using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Mappings;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Queries.GetAll;

internal sealed class GetAllScientificSpecialitiesGroupsQueryHandler(
    IScientificSpecialitiesGroupRepository scientificSpecialitiesGroupRepository) : IQueryHandler<GetAllScientificSpecialitiesGroupsQuery, PagedList<ScientificSpecialitiesGroupResponse>>
{
    public async ValueTask<PagedList<ScientificSpecialitiesGroupResponse>> Handle(GetAllScientificSpecialitiesGroupsQuery query, CancellationToken cancellationToken)
    {
        List<ScientificSpecialitiesGroup> scientificSpecialitiesGroups = await scientificSpecialitiesGroupRepository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.SearchTerm, 
            query.ScienceFieldId,
            query.IncludeScientificSpecialities,
            query.IgnoreIrrelevant);

        int scientificSpecialitiesGroupsCount = await scientificSpecialitiesGroupRepository.GetCountAsync(
            query.SearchTerm,
            query.ScienceFieldId,
            query.IgnoreIrrelevant);

        var scientificSpecialitiesGroupsList = PagedList<ScientificSpecialitiesGroupResponse>.Create(
            query.Page, 
            query.PageSize, 
            scientificSpecialitiesGroupsCount,
            scientificSpecialitiesGroups.Select(ssg => ssg.MapToResponse()));

        return scientificSpecialitiesGroupsList;
    }
}
