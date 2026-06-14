using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Application.SpecialityScienceBranches.Models;

namespace DissertationMeetings.Application.CouncilSpecialities.Models;

public record CouncilSpecialityResponse(
    Guid Id,
    Guid SpecialityScienceBranchId,
    SpecialityScienceBranchResponse? SpecialityScienceBranch,
    Guid CouncilId,
    CouncilResponse? Council,
    DateTime CreatedOnUtc,
    bool Irrelevant);
