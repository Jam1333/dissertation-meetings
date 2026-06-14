namespace DissertationMeetings.Application.TranscriptJobs.Models;

public record TranscriptJobSegment(
    string Speaker,
    string AssignedSpeaker,
    string? LlmSpeaker,
    double Similarity,
    bool IsReliable,
    bool HasContradiction,
    double Start,
    double End,
    string Text);
