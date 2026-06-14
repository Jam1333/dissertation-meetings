"use client";

import { TranscriptJob } from "@/entities";
import { DownloadFileButton } from "@/shared";
import { downloadTranscriptJobAudioAction } from "../api/downloadTranscriptJobAudioAction";

interface DownloadTranscriptJobAudioButtonProps {
  transcriptJob: TranscriptJob;
}

export const DownloadTranscriptJobAudioButton = ({
  transcriptJob,
}: DownloadTranscriptJobAudioButtonProps) => {
  return (
    <DownloadFileButton
      title="Скачать аудио"
      action={() => downloadTranscriptJobAudioAction(transcriptJob.id)}
      fileName={transcriptJob.audioFileName}
    />
  );
};
