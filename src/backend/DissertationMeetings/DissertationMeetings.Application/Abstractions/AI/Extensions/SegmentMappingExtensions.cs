using DissertationMeetings.Application.Abstractions.Transcripts;

namespace DissertationMeetings.Application.Abstractions.AI.Extensions;

public static class SegmentMappingExtensions
{
    public static TranscriptSegment MapToTranscriptSegment(this Segment segment)
    {
        return new TranscriptSegment(
            segment.AssignedSpeaker,
            segment.LlmSpeaker,
            segment.Similarity,
            SimilarityScale.SimilarityToString(segment.Similarity),
            segment.IsReliable,
            segment.HasContradiction,
            segment.Start,
            segment.End,
            segment.Text);
    }
}
