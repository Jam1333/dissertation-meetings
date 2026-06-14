using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.SpecialityScienceBranches;

public static class SpecialityScienceBranchErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Speciality science branch with id='{id}' wasn't found");
}
