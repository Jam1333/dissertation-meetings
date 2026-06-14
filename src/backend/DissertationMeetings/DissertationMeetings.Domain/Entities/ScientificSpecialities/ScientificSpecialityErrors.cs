using DissertationMeetings.Domain.Errors;
using DissertationMeetings.Domain.ResultPattern;

namespace DissertationMeetings.Domain.Entities.ScientificSpecialities;

public static class ScientificSpecialityErrors
{
    public static Error NotFound(Guid id) => new NotFoundError($"Scientific speciality with id='{id}' wasn't found");
    public static Error ExistsWithCipher(string cipher) => new ConflictError($"Scientific speciality with cipher='{cipher}' already exists");
}
