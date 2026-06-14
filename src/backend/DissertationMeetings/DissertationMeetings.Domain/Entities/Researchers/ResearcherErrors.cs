using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.Researchers;

public static class ResearcherErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Researcher with id='{id}' was not found");
}
