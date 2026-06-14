using DissertationMeetings.Application.Abstractions.Transcripts;

namespace DissertationMeetings.Application.Abstractions.AI;

public record Segment(
    string Speaker,
    string AssignedSpeaker,
    string? LlmSpeaker,
    double Similarity,
    bool IsReliable,
    bool HasContradiction,
    double Start,
    double End,
    string Text);
