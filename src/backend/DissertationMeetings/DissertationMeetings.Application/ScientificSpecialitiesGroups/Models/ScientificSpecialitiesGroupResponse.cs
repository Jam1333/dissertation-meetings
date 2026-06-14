using DissertationMeetings.Application.ScientificSpecialities.Models;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;

public record ScientificSpecialitiesGroupResponse(
    Guid Id,
    string Cipher,
    string Name,
    Guid ScienceFieldId,
    IEnumerable<ScientificSpecialityResponse> ScientificSpecialities,
    DateTime CreatedOnUtc,
    bool Irrelevant);
