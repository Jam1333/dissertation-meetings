"use client";

import { ActionButton } from "@/shared";
import { deleteCouncilMemberAction } from "../api/deleteCouncilMemberAction";
import { CouncilMember } from "@/entities";

interface DeleteCouncilMemberButtonProps {
  councilMember: CouncilMember;
}

export const DeleteCouncilMemberButton = ({
  councilMember,
}: DeleteCouncilMemberButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteCouncilMemberAction(councilMember)}
      color="error"
    />
  );
};
