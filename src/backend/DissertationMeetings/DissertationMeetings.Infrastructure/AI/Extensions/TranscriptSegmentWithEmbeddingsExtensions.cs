using DissertationMeetings.Application.Abstractions.AI;
using SpeechRecognition.HttpClient.Dtos;

namespace DissertationMeetings.Infrastructure.AI.Extensions;

internal static class TranscriptSegmentWithEmbeddingsExtensions
{
    public static Segment MapToSegment(this TranscriptSegmentWithEmbeddings transcriptSegment)
    {
        return new Segment(
            transcriptSegment.Speaker,
            transcriptSegment.AssignedSpeaker,
            null,
            transcriptSegment.Similarity,
            transcriptSegment.IsReliable,
            transcriptSegment.HasContradiction,
            transcriptSegment.Start,
            transcriptSegment.End,
            transcriptSegment.Text);
    }
}
