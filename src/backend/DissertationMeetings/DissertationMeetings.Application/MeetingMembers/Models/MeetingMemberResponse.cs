using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Application.MeetingMemberRoles.Models;
using DissertationMeetings.Domain.Entities.MeetingMembers;

namespace DissertationMeetings.Application.MeetingMembers.Models;

public record MeetingMemberResponse(
    Guid Id,
    Guid CouncilMemberId,
    CouncilMemberResponse? CouncilMember,
    Guid DissertationMeetingId,
    string PresenceInPerson,
    string ParticipationStatus,
    Guid MeetingMemberRoleId,
    MeetingMemberRoleResponse? MeetingMemberRole,
    DateTime CreatedOnUtc,
    bool Irrelevant);
