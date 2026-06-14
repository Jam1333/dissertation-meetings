"use client";

import { ScientificSpeciality } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteScientificSpecialityAction } from "../api/deleteScientificSpecialityAction";

interface DeleteScientificSpecialityButtonProps {
  scientificSpeciality: ScientificSpeciality;
}

export const DeleteScientificSpecialityButton = ({
  scientificSpeciality,
}: DeleteScientificSpecialityButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      color="error"
      action={() => deleteScientificSpecialityAction(scientificSpeciality)}
    />
  );
};
