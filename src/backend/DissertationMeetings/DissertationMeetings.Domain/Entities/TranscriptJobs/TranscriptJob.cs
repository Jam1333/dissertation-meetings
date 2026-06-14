using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.TranscriptJobs;

public sealed class TranscriptJob : Job
{
    public string AudioFileName { get; private set; }
    public byte[] AudioFileContent { get; private set; }
    public string? TranscriptFileName { get; private set; }
    public byte[]? TranscriptFileContent { get; private set; }
    public string? TranscriptDebugFileName { get; private set; }
    public byte[]? TranscriptDebugFileContent { get; private set; }
    public bool WithTextUpgrade { get; private set; }
    public bool WithSpeakerAssignation { get; private set; }
    public Guid DissertationMeetingId { get; private set; }
    public DissertationMeeting DissertationMeeting { get; set; } = null!;

    private TranscriptJob() { }

    private TranscriptJob(
        string audioFileName,
        byte[] audioFileContent,
        string? transcriptFileName,
        byte[]? transcriptFileContent,
        bool withTextUpgrade,
        bool withSpeakerAssignation,
        Guid dissertationMeetingId)
    {
        AudioFileName = audioFileName;
        AudioFileContent = audioFileContent;
        TranscriptFileName = transcriptFileName;
        TranscriptFileContent = transcriptFileContent;
        WithTextUpgrade = withTextUpgrade;
        WithSpeakerAssignation = withSpeakerAssignation;
        DissertationMeetingId = dissertationMeetingId;
    }

    public static TranscriptJob Create(
        string audioFileName,
        byte[] audioFileContent,
        bool withTextUpgrade,
        bool withSpeakerAssignation,
        Guid dissertationMeetingId)
    {
        return new TranscriptJob(
            audioFileName,
            audioFileContent,
            null,
            null,
            withTextUpgrade,
            withSpeakerAssignation,
            dissertationMeetingId);
    }

    public void ProvideTranscript(
        string transcriptFileName, 
        byte[] transcriptFileContent,
        string transcriptDebugFileName,
        byte[] transcriptDebugFileContent)
    {
        TranscriptFileName = transcriptFileName;
        TranscriptFileContent = transcriptFileContent;

        TranscriptDebugFileName = transcriptDebugFileName;
        TranscriptDebugFileContent = transcriptDebugFileContent;

        Status = JobStatus.Completed;
    }
}
