namespace DissertationMeetings.Application.ExpertVoiceSamples.Models;

public record ExpertVoiceSampleResponse(
    Guid Id,
    string FileName,
    byte[] FileContent,
    Guid ExpertId,
    DateTime CreatedOnUtc,
    bool Irrelevant);
