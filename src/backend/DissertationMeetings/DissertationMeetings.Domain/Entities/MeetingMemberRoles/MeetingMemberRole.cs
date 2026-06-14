using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.MeetingMemberRoles;

public sealed class MeetingMemberRole : Entity
{
    public string Name { get; private set; }
    public IEnumerable<MeetingMember> MeetingMembers { get; set; } = [];

    private MeetingMemberRole() { }

    private MeetingMemberRole(string name)
    {
        Name = name;
    }

    public static MeetingMemberRole Create(string name)
    {
        return new MeetingMemberRole(name);
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
