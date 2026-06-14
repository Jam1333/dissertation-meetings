"use client";

import { ExpertVoiceSample } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteExpertVoiceSampleAction } from "../api/deleteExpertVoiceSampleAction";

interface DeleteExpertVoiceSampleButtonProps {
  expertVoiceSample: ExpertVoiceSample;
}

export const DeleteExpertVoiceSampleButton = ({
  expertVoiceSample,
}: DeleteExpertVoiceSampleButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteExpertVoiceSampleAction(expertVoiceSample)}
      color="error"
    />
  );
};
