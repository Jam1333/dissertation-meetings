"use client";

import { ActionButton } from "@/shared";
import { deleteMeetingMemberRoleAction } from "../api/deleteMeetingMemberRoleAction";

interface DeleteMeetingMemberRoleButtonProps {
  id: string;
}

export const DeleteMeetingMemberRoleButton = ({
  id,
}: DeleteMeetingMemberRoleButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteMeetingMemberRoleAction(id)}
      color="error"
    />
  );
};
