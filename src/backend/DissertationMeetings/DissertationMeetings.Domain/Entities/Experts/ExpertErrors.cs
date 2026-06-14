using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.Experts;

public static class ExpertErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Expert with id='{id}' was not found");
}
