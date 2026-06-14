"use client";

import { ActionButton } from "@/shared";
import { toggleExpertVoiceSampleIrrelevantAction } from "../api/toggleExpertVoiceSampleIrrelevantAction";

interface ToggleExpertVoiceSampleIrrelevantButtonProps {
  id: string;
}

export const ToggleExpertVoiceSampleIrrelevantButton = ({
  id,
}: ToggleExpertVoiceSampleIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleExpertVoiceSampleIrrelevantAction(id)}
      color="error"
    />
  );
};
