"use client";

import { ActionButton } from "@/shared";
import { toggleExpertIrrelevantAction } from "../api/toggleExpertIrrelevantAction";

interface ToggleExpertIrrelevantButtonProps {
  id: string;
}

export const ToggleExpertIrrelevantButton = ({
  id,
}: ToggleExpertIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      color="error"
      action={() => toggleExpertIrrelevantAction(id)}
    />
  );
};
