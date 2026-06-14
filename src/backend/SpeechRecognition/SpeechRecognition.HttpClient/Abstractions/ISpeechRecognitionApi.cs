using Refit;
using SpeechRecognition.HttpClient.Dtos;

namespace SpeechRecognition.HttpClient.Abstractions;

public interface ISpeechRecognitionApi
{
    [Multipart]
    [Post("/transcribe")]
    Task<IEnumerable<TranscriptSegment>> Transcribe(
        [AliasAs("audio")] ByteArrayPart audio,
        [Query] int minSpeakers,
        [Query] int maxSpeakers);
    [Multipart]
    [Post("/transcribe-with-samples")]
    Task<IEnumerable<TranscriptSegmentWithEmbeddings>> TranscribeWithSamples(
        [AliasAs("audio")] ByteArrayPart audio,
        [AliasAs("samples")] IEnumerable<ByteArrayPart> voiceSamples,
        [Query] int minSpeakers,
        [Query] int maxSpeakers);
}
