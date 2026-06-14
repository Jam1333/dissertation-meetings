using DissertationMeetings.Application.Experts.Models;
using DissertationMeetings.Application.ExpertVoiceSamples.Mappings;
using DissertationMeetings.Domain.Entities.Experts;

namespace DissertationMeetings.Application.Experts.Mappings;

internal static class ExpertMappingExtensions
{
    public static ExpertResponse MapToResponse(this Expert expert)
    {
        return new ExpertResponse(
            expert.Id,
            expert.Name,
            expert.Surname,
            expert.Patronymic,
            expert.GetFullName(),
            expert.Degree,
            expert.PhoneNumber,
            expert.Address,
            expert.ExpertVoiceSamples.Select(evs => evs.MapToResponse()),
            expert.CreatedOnUtc,
            expert.Irrelevant);
    }
}
