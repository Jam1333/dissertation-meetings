using DissertationMeetings.Application.CouncilMemberRoles.Mappings;
using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Application.Experts.Mappings;
using DissertationMeetings.Domain.Entities.CouncilMembers;

namespace DissertationMeetings.Application.CouncilMembers.Mappings;

public static class CouncilMemberMappingExtensions
{
    public static CouncilMemberResponse MapToResponse(this CouncilMember councilMember)
    {
        return new CouncilMemberResponse(
            councilMember.Id,
            councilMember.ExpertId,
            councilMember.Expert?.MapToResponse(),
            councilMember.CouncilId,
            councilMember.CouncilMemberRoleId,
            councilMember.CouncilMemberRole?.MapToResponse(),
            councilMember.CreatedOnUtc,
            councilMember.Irrelevant);
    }
}
