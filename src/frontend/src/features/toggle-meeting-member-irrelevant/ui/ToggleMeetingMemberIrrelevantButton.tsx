"use client";

import { MeetingMember } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleMeetingMemberIrrelevantAction } from "../api/toggleMeetingMemberIrrelevantAction";

interface ToggleMeetingMemberIrrelevantButtonProps {
  meetingMember: MeetingMember;
}

export const ToggleMeetingMemberIrrelevantButton = ({
  meetingMember,
}: ToggleMeetingMemberIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleMeetingMemberIrrelevantAction(meetingMember)}
      color="error"
    />
  );
};
