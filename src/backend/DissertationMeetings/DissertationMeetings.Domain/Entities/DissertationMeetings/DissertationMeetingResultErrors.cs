using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.DissertationMeetings;

public static class DissertationMeetingResultErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Dissertation meeting result with id='{id}' was not found");
    public static Error AlreadyExists(Guid dissertationMeetingId) => new ConflictError($"Dissertation meeting with id='{dissertationMeetingId}' already has a result");
}
