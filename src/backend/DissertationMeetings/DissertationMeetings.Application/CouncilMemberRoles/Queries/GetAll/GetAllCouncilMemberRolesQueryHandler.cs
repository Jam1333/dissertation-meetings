using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilMemberRoles.Mappings;
using DissertationMeetings.Application.CouncilMemberRoles.Models;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Queries.GetAll;

internal sealed class GetAllCouncilMemberRolesQueryHandler(
    ICouncilMemberRoleRepository councilMemberRoleRepository) : IQueryHandler<GetAllCouncilMemberRolesQuery, PagedList<CouncilMemberRoleResponse>>
{
    public async ValueTask<PagedList<CouncilMemberRoleResponse>> Handle(GetAllCouncilMemberRolesQuery query, CancellationToken cancellationToken)
    {
        List<CouncilMemberRole> councilMemberRoles = await councilMemberRoleRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.SearchTerm,
            query.IgnoreIrrelevant);

        int totalCount = await councilMemberRoleRepository.GetCountAsync(
            query.SearchTerm,
            query.IgnoreIrrelevant);

        var councilMemberRolesList = PagedList<CouncilMemberRoleResponse>.Create(
            query.Page,
            query.PageSize,
            totalCount,
            councilMemberRoles.Select(cmr => cmr.MapToResponse()));

        return councilMemberRolesList;
    }
}
