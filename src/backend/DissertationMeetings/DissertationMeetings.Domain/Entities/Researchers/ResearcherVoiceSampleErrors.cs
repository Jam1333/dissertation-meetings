using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.Researchers;

public static class ResearcherVoiceSampleErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Researcher voice sample with id='{id}' was not found");
    public static Error NotFoundByResearcherId(Guid researcherId) => new NotFoundError($"Researcher voice sample with researcherId='{researcherId}' was not found");
}
