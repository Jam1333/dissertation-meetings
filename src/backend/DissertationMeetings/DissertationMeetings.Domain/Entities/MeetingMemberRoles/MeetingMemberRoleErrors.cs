using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.MeetingMemberRoles;

public static class MeetingMemberRoleErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Meeting member role with id='{id}' was not found");
}
