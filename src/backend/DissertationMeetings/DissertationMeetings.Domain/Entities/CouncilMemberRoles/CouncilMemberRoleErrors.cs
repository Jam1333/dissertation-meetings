using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.CouncilMemberRoles;

public static class CouncilMemberRoleErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Council member role with id='{id}' was not found");
}
