using DissertationMeetings.Application.Abstractions.Helpers;

namespace DissertationMeetings.Application.Abstractions.Transcripts;

public interface ITranscriptRenderer
{
    Task<FileResponse> RenderTranscriptAsync(TranscriptData transcriptData);
    Task<FileResponse> RenderTranscriptDebugAsync(TranscriptData transcriptData);
}
