"use client";

import { CouncilSpeciality } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleCouncilSpecialityIrrelevantAction } from "../api/toggleCouncilSpecialityIrrelevantAction";

interface ToggleCouncilSpecialityIrrelevantButtonProps {
  councilSpeciality: CouncilSpeciality;
}

export const ToggleCouncilSpecialityIrrelevantButton = ({
  councilSpeciality,
}: ToggleCouncilSpecialityIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleCouncilSpecialityIrrelevantAction(councilSpeciality)}
      color="error"
    />
  );
};
