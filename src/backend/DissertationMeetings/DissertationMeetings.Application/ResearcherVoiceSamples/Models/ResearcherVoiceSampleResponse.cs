namespace DissertationMeetings.Application.ResearcherVoiceSamples.Models;

public record ResearcherVoiceSampleResponse(
    Guid Id,
    string FileName,
    byte[] FileContent,
    Guid ResearcherId,
    DateTime CreatedOnUtc,
    bool Irrelevant);
