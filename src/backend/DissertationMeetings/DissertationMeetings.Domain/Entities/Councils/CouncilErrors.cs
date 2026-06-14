using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.Councils;

public static class CouncilErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Council with id='{id}' was not found");
    public static Error CipherExists(string cipher) => new ConflictError($"Council with cipher='{cipher}' already exists");
}
