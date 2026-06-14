"use client"

import { DissertationMeeting } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleDissertationMeetingIrrelevantAction } from "../api/toggleDissertationMeetingIrrelevantAction";

interface ToggleDissertationMeetingIrrelevantButtonProps {
  dissertationMeeting: DissertationMeeting;
}

export const ToggleDissertationMeetingIrrelevantButton = ({
  dissertationMeeting,
}: ToggleDissertationMeetingIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleDissertationMeetingIrrelevantAction(dissertationMeeting)}
      color="error"
    />
  );
};
