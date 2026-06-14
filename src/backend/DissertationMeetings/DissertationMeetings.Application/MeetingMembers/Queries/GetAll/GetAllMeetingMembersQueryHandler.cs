using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.MeetingMembers.Mappings;
using DissertationMeetings.Application.MeetingMembers.Models;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Queries.GetAll;

internal sealed class GetAllMeetingMembersQueryHandler(
    IMeetingMemberRepository meetingMemberRepository) : IQueryHandler<GetAllMeetingMembersQuery, PagedList<MeetingMemberResponse>>
{
    public async ValueTask<PagedList<MeetingMemberResponse>> Handle(GetAllMeetingMembersQuery query, CancellationToken cancellationToken)
    {
        List<MeetingMember> meetingMembers = await meetingMemberRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.DissertationMeetingId,
            query.CouncilMemberId,
            query.MeetingMemberRoleId,
            false,
            query.IgnoreIrrelevant);

        int totalCount = await meetingMemberRepository.GetCountAsync(
            query.DissertationMeetingId, 
            query.CouncilMemberId, 
            query.MeetingMemberRoleId, 
            query.IgnoreIrrelevant);

        var meetingMembersList = PagedList<MeetingMemberResponse>.Create(
            query.Page,
            query.PageSize,
            totalCount,
            meetingMembers.Select(mm => mm.MapToResponse()));

        return meetingMembersList;
    }
}
