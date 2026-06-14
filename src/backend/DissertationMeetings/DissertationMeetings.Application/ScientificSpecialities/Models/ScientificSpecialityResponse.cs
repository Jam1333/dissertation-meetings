using DissertationMeetings.Application.SpecialityScienceBranches.Models;

namespace DissertationMeetings.Application.ScientificSpecialities.Models;

public record ScientificSpecialityResponse(
    Guid Id,
    string Cipher,
    string Name,
    Guid ScientificSpecialitiesGroupId,
    IEnumerable<SpecialityScienceBranchResponse> SpecialityScienceBranches,
    DateTime CreatedOnUtc,
    bool Irrelevant);
