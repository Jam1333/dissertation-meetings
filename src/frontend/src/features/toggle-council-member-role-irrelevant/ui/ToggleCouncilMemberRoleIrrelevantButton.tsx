"use client";

import { ActionButton } from "@/shared";
import { toggleCouncilMemberIrrelevantAction } from "@/features/toggle-council-member-irrelevant/api/toggleCouncilMemberIrrelevantAction";

interface ToggleCouncilMemberRoleIrrelevantButtonProps {
  id: string;
}

export const ToggleCouncilMemberRoleIrrelevantButton = ({
  id,
}: ToggleCouncilMemberRoleIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleCouncilMemberIrrelevantAction(id)}
      color="error"
    />
  );
};
