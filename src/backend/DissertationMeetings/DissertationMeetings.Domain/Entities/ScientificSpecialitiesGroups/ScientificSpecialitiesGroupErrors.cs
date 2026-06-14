using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;

public static class ScientificSpecialitiesGroupErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Scientific specialities group with id='{id}' wasn't found");
    public static Error ExistsWithCipher(string cipher) => new ConflictError($"Scientific specialities group with cipher='{cipher}' already exists");
}
