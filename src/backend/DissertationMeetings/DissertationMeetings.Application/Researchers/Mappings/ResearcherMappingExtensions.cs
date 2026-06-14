using DissertationMeetings.Application.Researchers.Models;
using DissertationMeetings.Application.ResearcherVoiceSamples.Mappings;
using DissertationMeetings.Domain.Entities.Researchers;

namespace DissertationMeetings.Application.Researchers.Mappings;

internal static class ResearcherMappingExtensions
{
    public static ResearcherResponse MapToResponse(this Researcher researcher)
    {
        return new ResearcherResponse(
            researcher.Id,
            researcher.Name,
            researcher.Surname,
            researcher.Patronymic,
            researcher.GetFullName(),
            researcher.PhoneNumber,
            researcher.Address,
            researcher.ResearcherVoiceSamples.Select(rvs => rvs.MapToResponse()),
            researcher.CreatedOnUtc,
            researcher.Irrelevant);
    }
}
