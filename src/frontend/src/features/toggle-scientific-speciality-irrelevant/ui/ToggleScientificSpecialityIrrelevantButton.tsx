"use client";

import { ScientificSpeciality } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleScientificSpecialityIrrelevantAction } from "../api/toggleScientificSpecialityIrrelevantAction";

interface ToggleScientificSpecialityIrrelevantButtonProps {
  scientificSpeciality: ScientificSpeciality;
}

export const ToggleScientificSpecialityIrrelevantButton = ({
  scientificSpeciality,
}: ToggleScientificSpecialityIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      color="error"
      action={() =>
        toggleScientificSpecialityIrrelevantAction(scientificSpeciality)
      }
    />
  );
};
