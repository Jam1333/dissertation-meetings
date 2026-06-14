using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.ScienceFields;

public static class ScienceFieldErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Science field with id='{id}' wasn't found");
    public static Error ExistsWithCipher(string cipher) => new ConflictError($"Science field with cipher='{cipher}' already exists");
}
