using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.CouncilMembers;

public static class CouncilMemberErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Council member with id={id} was not found");
}
