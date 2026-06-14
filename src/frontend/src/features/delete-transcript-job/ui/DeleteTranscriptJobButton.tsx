"use client";

import { TranscriptJob } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteTranscriptJobAction } from "../api/deleteTranscriptJobAction";

interface DeleteTranscriptJobButtonProps {
  transcriptJob: TranscriptJob;
}

export const DeleteTranscriptJobButton = ({
  transcriptJob,
}: DeleteTranscriptJobButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteTranscriptJobAction(transcriptJob)}
      color="error"
    />
  );
};
