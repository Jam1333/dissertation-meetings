"use client";

import { ActionButton } from "@/shared";
import { toggleCouncilIrrelevantAction } from "../api/toggleCouncilIrrelevant";

interface ToggleCouncilIrrelevantButtonProps {
  id: string;
}

export const ToggleCouncilIrrelevantButton = ({
  id,
}: ToggleCouncilIrrelevantButtonProps) => {
  return (
    <>
      <ActionButton
        title="Переключить флаг неактуальности"
        color="error"
        action={() => toggleCouncilIrrelevantAction(id)}
      />
    </>
  );
};
