"use client";

import { TranscriptJob } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleTranscriptJobIrrelevantAction } from "../api/toggleTranscriptJobIrrelevantAction";

interface ToggleTranscriptJobIrrelevantButtonProps {
  transcriptJob: TranscriptJob;
}

export const ToggleTranscriptJobIrrelevantButton = ({
  transcriptJob,
}: ToggleTranscriptJobIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleTranscriptJobIrrelevantAction(transcriptJob)}
      color="error"
    />
  );
};
