using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.DissertationMeetings;

public static class DissertationMeetingErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Dissertation meeting with id='{id}' was not found");
}
