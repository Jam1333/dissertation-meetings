using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.MeetingMembers;

public sealed class MeetingMember : Entity
{
    public Guid CouncilMemberId { get; private set; }
    public CouncilMember CouncilMember { get; set; } = null!;
    public Guid DissertationMeetingId { get; private set; }
    public DissertationMeeting DissertationMeeting { get; set; } = null!;
    public PresenceStatus PresenceStatus { get; private set; }
    public ParticipationStatus ParticipationStatus { get; private set; }
    public Guid MeetingMemberRoleId { get; private set; }
    public MeetingMemberRole MeetingMemberRole { get; set; } = null!;

    private MeetingMember() { }

    private MeetingMember(
        Guid councilMemberId,
        Guid dissertationMeetingId,
        PresenceStatus presenceInPerson,
        ParticipationStatus participationStatus,
        Guid meetingMemberRoleId)
    {
        CouncilMemberId = councilMemberId;
        DissertationMeetingId = dissertationMeetingId;
        PresenceStatus = presenceInPerson;
        ParticipationStatus = participationStatus;
        MeetingMemberRoleId = meetingMemberRoleId;
    }

    public static MeetingMember Create(
        Guid councilMemberId,
        Guid dissertationMeetingId,
        PresenceStatus presenceInPerson,
        ParticipationStatus participationStatus,
        Guid meetingMemberRoleId)
    {
        return new MeetingMember(
            councilMemberId,
            dissertationMeetingId,
            presenceInPerson,
            participationStatus,
            meetingMemberRoleId);
    }

    public void UpdateStatus(PresenceStatus presenceInPerson, ParticipationStatus participationStatus)
    {
        PresenceStatus = presenceInPerson;
        ParticipationStatus = participationStatus;
    }
}
