using DissertationMeetings.Application.Councils.Mappings;
using DissertationMeetings.Application.CouncilSpecialities.Models;
using DissertationMeetings.Application.SpecialityScienceBranches.Mappings;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;

namespace DissertationMeetings.Application.CouncilSpecialities.Mappings;

internal static class CouncilSpecialityMappingExtensions
{
    public static CouncilSpecialityResponse MapToResponse(this CouncilSpeciality councilSpeciality)
    {
        return new CouncilSpecialityResponse(
            councilSpeciality.Id,
            councilSpeciality.SpecialityScienceBranchId,
            councilSpeciality.SpecialityScienceBranch?.MapToResponse(),
            councilSpeciality.CouncilId,
            councilSpeciality.Council?.MapToResponse(),
            councilSpeciality.CreatedOnUtc,
            councilSpeciality.Irrelevant);
    }
}
