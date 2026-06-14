import {
  DissertationMeetingLink,
  JobStatus,
  TranscriptJob,
  TranscriptJobCard,
  TranscriptJobsTableLink,
} from "@/entities";
import {
  DeleteTranscriptJobButton,
  DownloadTranscriptJobAudioButton,
  DownloadTranscriptJobFileButton,
  ToggleTranscriptJobIrrelevantButton,
} from "@/features";

interface TranscriptJobProfileProps {
  transcriptJob: TranscriptJob;
}

export const TranscriptJobProfile = ({
  transcriptJob,
}: TranscriptJobProfileProps) => {
  return (
    <TranscriptJobCard transcriptJob={transcriptJob}>
      {transcriptJob.status === JobStatus.Completed && (
        <>
          <DownloadTranscriptJobFileButton id={transcriptJob.id} />
          <DownloadTranscriptJobFileButton id={transcriptJob.id} isDebug />
        </>
      )}
      <DownloadTranscriptJobAudioButton transcriptJob={transcriptJob} />
      {transcriptJob.status !== JobStatus.InProcess && (
        <>
          <ToggleTranscriptJobIrrelevantButton transcriptJob={transcriptJob} />
          <DeleteTranscriptJobButton transcriptJob={transcriptJob} />
        </>
      )}
      <TranscriptJobsTableLink
        dissertationMeetingId={transcriptJob.dissertationMeetingId}
      />
      <DissertationMeetingLink id={transcriptJob.dissertationMeetingId} />
    </TranscriptJobCard>
  );
};
