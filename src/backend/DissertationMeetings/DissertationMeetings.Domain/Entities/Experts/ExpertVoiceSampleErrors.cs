using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.Experts;

public static class ExpertVoiceSampleErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Expert voice sample with id='{id}' was not found");
    public static Error NotFoundByExpertId(Guid expertId) => new NotFoundError($"Expert voice sample with expertId='{expertId}' was not found");
}
