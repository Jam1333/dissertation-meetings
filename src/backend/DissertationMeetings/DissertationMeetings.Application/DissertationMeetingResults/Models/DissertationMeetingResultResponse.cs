namespace DissertationMeetings.Application.DissertationMeetingResults.Models;

public record DissertationMeetingResultResponse(
    Guid Id,
    Guid DissertationMeetingId,
    int PositiveVotes,
    int NegativeVotes,
    DateTime CreatedOnUtc,
    bool Irrelevant);
