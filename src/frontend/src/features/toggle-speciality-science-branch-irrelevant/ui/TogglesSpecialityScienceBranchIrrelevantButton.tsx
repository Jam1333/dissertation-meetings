"use client";

import { ActionButton } from "@/shared";
import { toggleSpecialityScienceBranchIrrelevantAction } from "../api/toggleSpecialityScienceBranchIrrelevantAction";

interface ToggleSpecialityScienceBranchIrrelevantButtonProps {
  id: string;
}

export const ToggleSpecialityScienceBranchIrrelevantButton = ({
  id,
}: ToggleSpecialityScienceBranchIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      color="error"
      action={() => toggleSpecialityScienceBranchIrrelevantAction(id)}
    />
  );
};
