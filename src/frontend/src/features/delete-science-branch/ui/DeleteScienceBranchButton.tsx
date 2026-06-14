"use client";

import { ActionButton } from "@/shared";
import { deleteScienceBranchAction } from "../api/deleteScienceBranchAction";

interface DeleteScienceBranchButtonProps {
  id: string;
}

export const DeleteScienceBranchButton = ({
  id,
}: DeleteScienceBranchButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      color="error"
      action={() => deleteScienceBranchAction(id)}
    />
  );
};
