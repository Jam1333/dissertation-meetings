using DissertationMeetings.Application.CouncilMembers.Mappings;
using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Application.CouncilSpecialities.Mappings;
using DissertationMeetings.Domain.Entities.Councils;

namespace DissertationMeetings.Application.Councils.Mappings;

internal static class CouncilMappingExtensions
{
    public static CouncilResponse MapToResponse(this Council council)
    {
        return new CouncilResponse(
            council.Id,
            council.Cipher,
            council.Name,
            council.Address,
            council.CouncilSpecialities.Select(cs => cs.MapToResponse()),
            council.CouncilMembers.Select(cm => cm.MapToResponse()),
            council.CreatedOnUtc,
            council.Irrelevant);
    }
}
