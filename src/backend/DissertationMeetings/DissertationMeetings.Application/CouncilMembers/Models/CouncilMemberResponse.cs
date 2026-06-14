using DissertationMeetings.Application.CouncilMemberRoles.Models;
using DissertationMeetings.Application.Experts.Models;

namespace DissertationMeetings.Application.CouncilMembers.Models;

public record CouncilMemberResponse(
    Guid Id,
    Guid ExpertId,
    ExpertResponse? Expert,
    Guid CouncilId,
    Guid CouncilMemberRoleId,
    CouncilMemberRoleResponse? CouncilMemberRole,
    DateTime CreatedOnUtc,
    bool Irrelevant);
