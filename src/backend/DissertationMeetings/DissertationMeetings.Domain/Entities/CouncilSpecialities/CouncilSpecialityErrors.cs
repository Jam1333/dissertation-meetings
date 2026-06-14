using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.CouncilSpecialities;

public static class CouncilSpecialityErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Council speciality with id='{id}' was not found");
}
