using DissertationMeetings.Application.ScientificSpecialities.Mappings;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Mappings;

internal static class ScientificSpecialitiesGroupMappingExtensions
{
    public static ScientificSpecialitiesGroupResponse MapToResponse(this ScientificSpecialitiesGroup scientificSpecialitiesGroup)
    {
        return new ScientificSpecialitiesGroupResponse(
            scientificSpecialitiesGroup.Id,
            scientificSpecialitiesGroup.Cipher,
            scientificSpecialitiesGroup.Name,
            scientificSpecialitiesGroup.ScienceFieldId,
            scientificSpecialitiesGroup.ScientificSpecialities.Select(ss => ss.MapToResponse()),
            scientificSpecialitiesGroup.CreatedOnUtc,
            scientificSpecialitiesGroup.Irrelevant);
    }
}
