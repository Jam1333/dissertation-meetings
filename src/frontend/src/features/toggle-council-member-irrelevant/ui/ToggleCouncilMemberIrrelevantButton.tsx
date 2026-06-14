"use client";

import { ActionButton } from "@/shared";
import { toggleCouncilMemberIrrelevantAction } from "../api/toggleCouncilMemberIrrelevantAction";

interface ToggleCouncilMemberIrrelevantButtonProps {
  id: string;
}

export const ToggleCouncilMemberIrrelevantButton = ({
  id,
}: ToggleCouncilMemberIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleCouncilMemberIrrelevantAction(id)}
      color="error"
    />
  );
};
