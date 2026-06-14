using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilSpecialities.Mappings;
using DissertationMeetings.Application.CouncilSpecialities.Models;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Queries.GetAll;

internal sealed class GetAllCouncilSpecialitiesQueryHandler(
    ICouncilSpecialityRepository councilSpecialityRepository) : IQueryHandler<GetAllCouncilSpecialitiesQuery, PagedList<CouncilSpecialityResponse>>
{
    public async ValueTask<PagedList<CouncilSpecialityResponse>> Handle(GetAllCouncilSpecialitiesQuery query, CancellationToken cancellationToken)
    {
        List<CouncilSpeciality> councilSpecialities = await councilSpecialityRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.SpecialityScienceBranchId,
            query.CouncilId,
            query.IgnoreIrrelevant);

        int totalCount = await councilSpecialityRepository.GetCountAsync(
            query.SpecialityScienceBranchId,
            query.CouncilId,
            query.IgnoreIrrelevant);

        var councilSpecialitiesList = PagedList<CouncilSpecialityResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            councilSpecialities.Select(cs => cs.MapToResponse()));

        return councilSpecialitiesList;
    }
}
