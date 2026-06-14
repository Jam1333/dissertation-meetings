using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Application.Abstractions.Transcripts;
using DissertationMeetings.Application.TranscriptJobs.Models;

namespace DissertationMeetings.Application.TranscriptJobs.Mappings;

internal static class TranscriptJobSegmentMappingExtensions
{
    public static Segment MapToSegment(this TranscriptJobSegment transcriptJobSegment)
    {
        return new Segment(
            transcriptJobSegment.Speaker,
            transcriptJobSegment.AssignedSpeaker,
            transcriptJobSegment.LlmSpeaker,
            transcriptJobSegment.Similarity,
            transcriptJobSegment.IsReliable,
            transcriptJobSegment.HasContradiction,
            transcriptJobSegment.Start,
            transcriptJobSegment.End,
            transcriptJobSegment.Text);
    }

    public static TranscriptSegment MapToTranscriptSegment(this TranscriptJobSegment transcriptJobSegment)
    {
        return new TranscriptSegment(
            transcriptJobSegment.AssignedSpeaker,
            transcriptJobSegment.LlmSpeaker,
            transcriptJobSegment.Similarity,
            SimilarityScale.SimilarityToString(transcriptJobSegment.Similarity),
            transcriptJobSegment.IsReliable,
            transcriptJobSegment.HasContradiction,
            transcriptJobSegment.Start,
            transcriptJobSegment.End,
            transcriptJobSegment.Text);
    }
}
