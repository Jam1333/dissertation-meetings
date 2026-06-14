"use client";

import { ResearcherVoiceSample } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleResearcherVoiceSampleIrrelevantAction } from "../api/toggleResearcherVoiceSampleIrrelevant";

interface ToggleResearcherVoiceSampleIrrelevantButtonProps {
  researcherVoiceSample: ResearcherVoiceSample;
}

export const ToggleResearcherVoiceSampleIrrelevantButton = ({
  researcherVoiceSample,
}: ToggleResearcherVoiceSampleIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() =>
        toggleResearcherVoiceSampleIrrelevantAction(researcherVoiceSample)
      }
      color="error"
    />
  );
};
