namespace DissertationMeetings.Application.Abstractions.Transcripts;

public record TranscriptSegment(
    string AssignedSpeaker,
    string? LlmSpeaker,
    double Similarity,
    string SimilarityStatus,
    bool IsReliable,
    bool HasContradiction,
    double Start,
    double End,
    string Text);
