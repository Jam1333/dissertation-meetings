using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.MeetingMemberRoles.Mappings;
using DissertationMeetings.Application.MeetingMemberRoles.Models;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Queries.GetAll;

internal sealed class GetAllMeetingMemberRolesQueryHandler(
    IMeetingMemberRoleRepository meetingMemberRoleRepository) : IQueryHandler<GetAllMeetingMemberRolesQuery, PagedList<MeetingMemberRoleResponse>>
{
    public async ValueTask<PagedList<MeetingMemberRoleResponse>> Handle(GetAllMeetingMemberRolesQuery query, CancellationToken cancellationToken)
    {
        List<MeetingMemberRole> meetingMemberRoles = await meetingMemberRoleRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.SearchTerm,
            query.IgnoreIrrelevant);

        int totalCount = await meetingMemberRoleRepository.GetCountAsync(
            query.SearchTerm,
            query.IgnoreIrrelevant);

        var meetingMemberRolesList = PagedList<MeetingMemberRoleResponse>.Create(
            query.Page,
            query.PageSize,
            totalCount,
            meetingMemberRoles.Select(mmr => mmr.MapToResponse()));

        return meetingMemberRolesList;
    }
}
