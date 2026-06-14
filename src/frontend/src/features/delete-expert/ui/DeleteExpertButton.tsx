"use client";

import { ActionButton } from "@/shared";
import { deleteExpertAction } from "../api/deleteExpertAction";

interface DeleteExpertButtonProps {
  id: string;
}

export const DeleteExpertButton = ({ id }: DeleteExpertButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      color="error"
      action={() => deleteExpertAction(id)}
    />
  );
};
