using DissertationMeetings.Application.MeetingMemberRoles.Models;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;

namespace DissertationMeetings.Application.MeetingMemberRoles.Mappings;

internal static class MeetingMemberRoleMappingExtensions
{
    public static MeetingMemberRoleResponse MapToResponse(this MeetingMemberRole meetingMemberRole)
    {
        return new MeetingMemberRoleResponse(
            meetingMemberRole.Id,
            meetingMemberRole.Name,
            meetingMemberRole.CreatedOnUtc,
            meetingMemberRole.Irrelevant);
    }
}
