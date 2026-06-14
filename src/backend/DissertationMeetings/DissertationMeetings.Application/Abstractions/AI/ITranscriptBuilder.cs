using DissertationMeetings.Application.Abstractions.Helpers;

namespace DissertationMeetings.Application.Abstractions.AI;

public interface ITranscriptBuilder
{
    Task<IReadOnlyList<Segment>> GetSegmentsAsync(
        FileResponse audio, 
        IEnumerable<FileResponse> voiceSamples, 
        int minSpeakersCount, 
        int maxSpeakersCount);
}
