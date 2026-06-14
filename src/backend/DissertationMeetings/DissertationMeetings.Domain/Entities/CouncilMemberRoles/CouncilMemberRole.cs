using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.CouncilMemberRoles;

public sealed class CouncilMemberRole : Entity
{
    public string Name { get; private set; }
    public IEnumerable<CouncilMember> CouncilMembers { get; set; } = [];

    private CouncilMemberRole() { }

    private CouncilMemberRole(string name)
    {
        Name = name;
    }

    public static CouncilMemberRole Create(string name)
    {
        return new CouncilMemberRole(name);
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
