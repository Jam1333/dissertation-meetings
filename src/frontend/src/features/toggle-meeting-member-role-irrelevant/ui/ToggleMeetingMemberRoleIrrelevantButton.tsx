"use client";

import { ActionButton } from "@/shared";
import { toggleMeetingMemberRoleIrrelevantAction } from "../api/toggleMeetingMemberRoleIrrelevant";

interface ToggleMeetingMemberRoleIrrelevantButtonProps {
  id: string;
}

export const ToggleMeetingMemberRoleIrrelevantButton = ({
  id,
}: ToggleMeetingMemberRoleIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleMeetingMemberRoleIrrelevantAction(id)}
      color="error"
    />
  );
};
