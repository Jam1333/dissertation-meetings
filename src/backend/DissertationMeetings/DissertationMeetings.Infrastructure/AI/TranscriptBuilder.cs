using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Infrastructure.AI.Extensions;
using SpeechRecognition.HttpClient.Abstractions;

namespace DissertationMeetings.Infrastructure.AI;

internal sealed class TranscriptBuilder(
    ISpeechRecognitionApi speechRecognitionApi) : ITranscriptBuilder
{
    public async Task<IReadOnlyList<Segment>> GetSegmentsAsync(
        FileResponse audio, 
        IEnumerable<FileResponse> voiceSamples, 
        int minSpeakersCount, 
        int maxSpeakersCount)
    {
        var transcriptSegments = await speechRecognitionApi.TranscribeWithSamples(
            audio.MapToByteArrayPart(),
            voiceSamples.Select(vs => vs.MapToByteArrayPart()),
            minSpeakersCount,
            maxSpeakersCount);

        return transcriptSegments
            .Select(ts => ts.MapToSegment())
            .ToList();
    }
}
