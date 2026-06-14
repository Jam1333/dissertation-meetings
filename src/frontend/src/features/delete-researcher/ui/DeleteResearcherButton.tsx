"use client";

import { ActionButton } from "@/shared";
import { deleteResearcherAction } from "../api/deleteResearcherAction";

interface DeleteResearcherButtonProps {
  id: string;
}

export const DeleteResearcherButton = ({ id }: DeleteResearcherButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      color="error"
      action={() => deleteResearcherAction(id)}
    />
  );
};
