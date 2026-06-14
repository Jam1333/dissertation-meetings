"use client";

import { ActionButton } from "@/shared";
import { toggleScienceBranchIrrelevantAcion } from "../api/toggleScienceBranchIrrelevantAction";

interface ToggleScienceBranchIrrelevantButtonProps {
  id: string;
}

export const ToggleScienceBranchIrrelevantButton = ({
  id,
}: ToggleScienceBranchIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      color="error"
      action={() => toggleScienceBranchIrrelevantAcion(id)}
    />
  );
};
