"use client";

import { ActionButton } from "@/shared";
import { deleteCouncilAction } from "../api/deleteCouncilAction";

interface DeleteCouncilButtonProps {
  id: string;
}

export const DeleteCouncilButton = ({ id }: DeleteCouncilButtonProps) => {
  return (
    <>
      <ActionButton
        title="Удалить"
        color="error"
        action={() => deleteCouncilAction(id)}
      />
    </>
  );
};
