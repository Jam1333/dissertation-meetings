using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.TranscriptJobs;

public static class TranscriptJobErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Transcript job with id='{id}' wasn't found");
    public static Error ResultNotFound(Guid id) => new NotFoundError($"Transcript job with id='{id}' has no result");
    public static Error JobInProcess(Guid id) => new ConflictError($"Transcript job with id='{id}' is currently in process");
}
