"use client";

import { ActionButton } from "@/shared";
import { toggleResearcherIrrelevantAction } from "../api/toggleResearcherIrrelevantAction";

interface ToggleResearcherIrrelevantButtonProps {
  id: string;
}

export const ToggleResearcherIrrelevantButton = ({
  id,
}: ToggleResearcherIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      color="error"
      action={() => toggleResearcherIrrelevantAction(id)}
    />
  );
};
