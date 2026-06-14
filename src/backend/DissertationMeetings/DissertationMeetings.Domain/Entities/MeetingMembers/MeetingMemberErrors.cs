using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.MeetingMembers;

public static class MeetingMemberErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Meeting member with id='{id}' was not found");
}
