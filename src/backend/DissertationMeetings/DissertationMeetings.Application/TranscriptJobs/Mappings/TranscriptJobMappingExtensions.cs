using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.TranscriptJobs.Models;
using DissertationMeetings.Domain.Entities.TranscriptJobs;

namespace DissertationMeetings.Application.TranscriptJobs.Mappings;

internal static class TranscriptJobMappingExtensions
{
    public static TranscriptJobResponse MapToResponse(this TranscriptJob transcriptJob)
    {
        return new TranscriptJobResponse(
            transcriptJob.Id,
            transcriptJob.AudioFileName,
            transcriptJob.TranscriptFileName,
            transcriptJob.TranscriptDebugFileName,
            transcriptJob.WithTextUpgrade,
            transcriptJob.WithSpeakerAssignation,
            transcriptJob.Status.ToString(),
            transcriptJob.ErrorMessage,
            transcriptJob.DissertationMeetingId,
            transcriptJob.CreatedOnUtc,
            transcriptJob.Irrelevant);
    }

    public static FileResponse MapToAudioFileResponse(this TranscriptJob transcriptJob)
    {
        return new FileResponse(
            transcriptJob.AudioFileName,
            transcriptJob.AudioFileContent);
    }

    public static FileResponse? MapToTranscriptFileResponse(this TranscriptJob transcriptJob)
    {
        if (transcriptJob.TranscriptFileName is null ||
            transcriptJob.TranscriptFileContent is null)
        {
            return null;
        }

        return new FileResponse(
            transcriptJob.TranscriptFileName,
            transcriptJob.TranscriptFileContent);
    }

    public static FileResponse? MapToTranscriptDebugFileResponse(this TranscriptJob transcriptJob)
    {
        if (transcriptJob.TranscriptDebugFileName is null ||
            transcriptJob.TranscriptDebugFileContent is null)
        {
            return null;
        }

        return new FileResponse(
            transcriptJob.TranscriptDebugFileName,
            transcriptJob.TranscriptDebugFileContent);
    }
}
