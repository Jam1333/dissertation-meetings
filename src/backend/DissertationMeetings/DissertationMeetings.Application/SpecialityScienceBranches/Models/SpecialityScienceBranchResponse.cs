using DissertationMeetings.Application.ScienceBranches.Models;
using DissertationMeetings.Application.ScientificSpecialities.Models;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Models;

public record SpecialityScienceBranchResponse(
    Guid Id,
    Guid ScientificSpecialityId,
    ScientificSpecialityResponse? ScientificSpeciality,
    Guid ScienceBranchId,
    ScienceBranchResponse? ScienceBranch,
    DateTime CreatedOnUtc,
    bool Irrelevant);
