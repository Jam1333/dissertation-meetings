"use client";

import { DissertationMeeting } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteDissertationMeetingAction } from "../api/deleteDissertationMeetingAction";

interface DeleteDissertationMeetingButtonProps {
  dissertationMeeting: DissertationMeeting;
}

export const DeleteDissertationMeetingButton = ({
  dissertationMeeting,
}: DeleteDissertationMeetingButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteDissertationMeetingAction(dissertationMeeting)}
      color="error"
    />
  );
};
