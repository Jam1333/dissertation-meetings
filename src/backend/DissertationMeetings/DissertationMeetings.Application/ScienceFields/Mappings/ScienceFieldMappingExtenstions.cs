using DissertationMeetings.Application.ScienceFields.Models;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Mappings;
using DissertationMeetings.Domain.Entities.ScienceFields;

namespace DissertationMeetings.Application.ScienceFields.Mappings;

internal static class ScienceFieldMappingExtenstions
{
    public static ScienceFieldResponse MapToResponse(this ScienceField scienceField)
    {
        return new ScienceFieldResponse(
            scienceField.Id,
            scienceField.Cipher,
            scienceField.Name,
            scienceField.ScientificSpecialitiesGroups.Select(ssg => ssg.MapToResponse()),
            scienceField.CreatedOnUtc,
            scienceField.Irrelevant);
    }
}
