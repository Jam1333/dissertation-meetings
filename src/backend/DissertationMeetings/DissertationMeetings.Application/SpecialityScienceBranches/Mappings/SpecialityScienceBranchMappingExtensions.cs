using DissertationMeetings.Application.ScienceBranches.Mappings;
using DissertationMeetings.Application.ScientificSpecialities.Mappings;
using DissertationMeetings.Application.SpecialityScienceBranches.Mappings;
using DissertationMeetings.Application.SpecialityScienceBranches.Models;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Mappings;

internal static class SpecialityScienceBranchMappingExtensions
{
    public static SpecialityScienceBranchResponse MapToResponse(this SpecialityScienceBranch specialityScienceBranch)
    {
        return new SpecialityScienceBranchResponse(
            specialityScienceBranch.Id,
            specialityScienceBranch.ScientificSpecialityId,
            specialityScienceBranch.ScientificSpeciality?.MapToResponse(),
            specialityScienceBranch.ScienceBranchId,
            specialityScienceBranch.ScienceBranch?.MapToResponse(),
            specialityScienceBranch.CreatedOnUtc,
            specialityScienceBranch.Irrelevant);
    }
}
