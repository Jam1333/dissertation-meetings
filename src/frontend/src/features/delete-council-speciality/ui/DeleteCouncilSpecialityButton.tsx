"use client";

import { CouncilSpeciality } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteCouncilSpecialityAction } from "../api/deleteCouncilSpecialityAction";

interface DeleteCouncilSpecialityButtonProps {
  councilSpeciality: CouncilSpeciality;
}

export const DeleteCouncilSpecialityButton = ({
  councilSpeciality,
}: DeleteCouncilSpecialityButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteCouncilSpecialityAction(councilSpeciality)}
      color="error"
    />
  );
};
