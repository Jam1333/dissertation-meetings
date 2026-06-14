"use client";

import { MeetingMember } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteMeetingMemberAction } from "../api/deleteMeetingMemberAction";

interface DeleteMeetingMemberButtonProps {
  meetingMember: MeetingMember;
}

export const DeleteMeetingMemberButton = ({
  meetingMember,
}: DeleteMeetingMemberButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteMeetingMemberAction(meetingMember)}
      color="error"
    />
  );
};
