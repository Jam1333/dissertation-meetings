using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScientificSpecialities.Mappings;
using DissertationMeetings.Application.ScientificSpecialities.Models;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialities.Queries.GetAll;

internal sealed class GetAllScientificSpecialitiesQueryHandler(
    IScientificSpecialityRepository scientificSpecialityRepository) : IQueryHandler<GetAllScientificSpecialitiesQuery, PagedList<ScientificSpecialityResponse>>
{
    public async ValueTask<PagedList<ScientificSpecialityResponse>> Handle(GetAllScientificSpecialitiesQuery query, CancellationToken cancellationToken)
    {
        List<ScientificSpeciality> scientificSpecialities = await scientificSpecialityRepository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.SearchTerm, 
            query.ScientificSpecialitiesGroupId,
            query.IncludeSpecialityScienceBranches,
            query.IncludeSpecialityScienceBranches);

        int count = await scientificSpecialityRepository.GetCountAsync(
            query.SearchTerm, 
            query.ScientificSpecialitiesGroupId, 
            query.IgnoreIrrelevant);

        var scientificSpecialitiesList = PagedList<ScientificSpecialityResponse>.Create(
            query.Page,
            query.PageSize,
            count,
            scientificSpecialities.Select(ss => ss.MapToResponse()));

        return scientificSpecialitiesList;
    }
}
