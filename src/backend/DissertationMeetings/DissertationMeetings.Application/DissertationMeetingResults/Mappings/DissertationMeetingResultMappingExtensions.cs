using DissertationMeetings.Application.DissertationMeetingResults.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;

namespace DissertationMeetings.Application.DissertationMeetingResults.Mappings;

internal static class DissertationMeetingResultMappingExtensions
{
    public static DissertationMeetingResultResponse MapToResponse(this DissertationMeetingResult dissertationMeetingResult)
    {
        return new DissertationMeetingResultResponse(
            dissertationMeetingResult.Id,
            dissertationMeetingResult.DissertationMeetingId,
            dissertationMeetingResult.PositiveVotes,
            dissertationMeetingResult.NegativeVotes,
            dissertationMeetingResult.CreatedOnUtc,
            dissertationMeetingResult.Irrelevant);
    }
}
