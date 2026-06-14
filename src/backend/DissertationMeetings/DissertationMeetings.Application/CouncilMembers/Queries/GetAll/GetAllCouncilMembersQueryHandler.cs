using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilMembers.Mappings;
using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Queries.GetAll;

internal sealed class GetAllCouncilMembersQueryHandler(
    ICouncilMemberRepository councilMemberRepository) : IQueryHandler<GetAllCouncilMembersQuery, PagedList<CouncilMemberResponse>>
{
    public async ValueTask<PagedList<CouncilMemberResponse>> Handle(GetAllCouncilMembersQuery query, CancellationToken cancellationToken)
    {
        List<CouncilMember> councilMembers = await councilMemberRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.CouncilId,
            query.ExpertId,
            query.CouncilMemberRoleId,
            query.IgnoreIrrelevant);

        int totalCount = await councilMemberRepository.GetCountAsync(
            query.CouncilId,
            query.ExpertId,
            query.CouncilMemberRoleId,
            query.IgnoreIrrelevant);

        var councilMembersList = PagedList<CouncilMemberResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            councilMembers.Select(cm => cm.MapToResponse()));

        return councilMembersList;
    }
}
