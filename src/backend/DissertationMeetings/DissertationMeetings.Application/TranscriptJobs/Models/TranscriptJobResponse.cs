namespace DissertationMeetings.Application.TranscriptJobs.Models;

public record TranscriptJobResponse(
    Guid Id,
    string AudioFileName,
    string? TranscriptFileName,
    string? TranscriptDebugFileName,
    bool WithTextUpgrade,
    bool WithSpeakerAssignation,
    string Status,
    string? ErrorMessage,
    Guid DissertationMeetingId,
    DateTime CreatedOnUtc,
    bool Irrelevant);
