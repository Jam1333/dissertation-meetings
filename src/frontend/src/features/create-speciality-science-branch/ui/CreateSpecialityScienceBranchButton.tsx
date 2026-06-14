"use client";

import { ActionButton } from "@/shared";
import { createSpecialityScienceBranchAction } from "../api/createSpecialityScienceBranchAction";

interface CreateSpecialityScienceBranchButtonProps {
  scientificSpecialityId: string;
  scienceBranchId: string;
}

export const CreateSpecialityScienceBranchButton = ({
  scientificSpecialityId,
  scienceBranchId,
}: CreateSpecialityScienceBranchButtonProps) => {
  return (
    <ActionButton
      title="Добавить"
      color="info"
      action={() =>
        createSpecialityScienceBranchAction(
          scientificSpecialityId,
          scienceBranchId,
        )
      }
    />
  );
};
