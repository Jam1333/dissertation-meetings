using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.CouncilMembers;

public sealed class CouncilMember : Entity
{
    public Guid ExpertId { get; private set; }
    public Expert Expert { get; set; } = null!;
    public Guid CouncilId { get; private set; }
    public Council Council { get; set; } = null!;
    public Guid CouncilMemberRoleId { get; private set; }
    public CouncilMemberRole CouncilMemberRole { get; set; } = null!;
    public IEnumerable<MeetingMember> MeetingMembers { get; set; } = [];

    private CouncilMember() { }

    private CouncilMember(
        Guid expertId, 
        Guid councilId, 
        Guid councilMemberRoleId)
    {
        ExpertId = expertId;
        CouncilId = councilId;
        CouncilMemberRoleId = councilMemberRoleId;
    }

    public static CouncilMember Create(
        Guid expertId, 
        Guid councilId, 
        Guid councilMemberRoleId)
    {
        return new CouncilMember(
            expertId,
            councilId,
            councilMemberRoleId);
    }
}
