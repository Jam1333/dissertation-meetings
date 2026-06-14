"use client"

import { ScientificSpecialityGroup } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleScientificSpecialityGroupIrrelevantAction } from "../api/toggleScientificSpecialityGroupIrrelevantAction";

interface ToggleScientificSpecialityGroupIrrelevantButtonProps {
  scientificSpecialityGroup: ScientificSpecialityGroup;
}

export const ToggleScientificSpecialityGroupIrrelevantButton = ({
  scientificSpecialityGroup,
}: ToggleScientificSpecialityGroupIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      color="error"
      action={() =>
        toggleScientificSpecialityGroupIrrelevantAction(
          scientificSpecialityGroup,
        )
      }
    />
  );
};
