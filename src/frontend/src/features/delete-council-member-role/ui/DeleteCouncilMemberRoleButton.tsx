"use client"

import { ActionButton } from "@/shared";
import { deleteCouncilMemberRoleAction } from "../api/deleteCouncilMemberRoleAction";

interface DeleteCouncilMemberRoleButtonProps {
  id: string;
}

export const DeleteCouncilMemberRoleButton = ({
  id,
}: DeleteCouncilMemberRoleButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteCouncilMemberRoleAction(id)}
      color="error"
    />
  );
};
