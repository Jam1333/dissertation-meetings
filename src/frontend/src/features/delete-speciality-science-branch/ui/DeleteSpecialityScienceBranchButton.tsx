"use client";

import { SpecialityScienceBranch } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteSpecialityScienceBranchAction } from "../api/deleteSpecialityScienceBranchAction";

interface DeleteSpecialityScienceBranchButtonProps {
  specialityScienceBranch: SpecialityScienceBranch;
}

export const DeleteSpecialityScienceBranchButton = ({
  specialityScienceBranch,
}: DeleteSpecialityScienceBranchButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      color="error"
      action={() =>
        deleteSpecialityScienceBranchAction(specialityScienceBranch)
      }
    />
  );
};
