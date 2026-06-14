using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.ScienceBranches;

public static class ScienceBranchErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Science branch with id='{id}' wasn't found");
}
