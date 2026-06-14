using DissertationMeetings.Application.ScientificSpecialities.Models;
using DissertationMeetings.Application.SpecialityScienceBranches.Mappings;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;

namespace DissertationMeetings.Application.ScientificSpecialities.Mappings;

internal static class ScientificSpecialityMappingExtensions
{
    public static ScientificSpecialityResponse MapToResponse(this ScientificSpeciality scientificSpeciality)
    {
        return new ScientificSpecialityResponse(
            scientificSpeciality.Id,
            scientificSpeciality.Cipher,
            scientificSpeciality.Name,
            scientificSpeciality.ScientificSpecialitiesGroupId,
            scientificSpeciality.SpecialityScienceBranches.Select(ssb => ssb.MapToResponse()),
            scientificSpeciality.CreatedOnUtc,
            scientificSpeciality.Irrelevant);
    }
}
