using DissertationMeetings.Application.CouncilMemberRoles.Models;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;

namespace DissertationMeetings.Application.CouncilMemberRoles.Mappings;

public static class CouncilMemberRoleMappingExtensions
{
    public static CouncilMemberRoleResponse MapToResponse(this CouncilMemberRole councilMemberRole)
    {
        return new CouncilMemberRoleResponse(
            councilMemberRole.Id,
            councilMemberRole.Name,
            councilMemberRole.CreatedOnUtc,
            councilMemberRole.Irrelevant);
    }
}
