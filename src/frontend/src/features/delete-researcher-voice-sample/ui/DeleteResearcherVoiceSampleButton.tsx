"use client";

import { ResearcherVoiceSample } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteResearcherVoiceSampleAction } from "../api/deleteResearcherVoiceSampleAction";

interface DeleteResearcherVoiceSampleButtonProps {
  researcherVoiceSample: ResearcherVoiceSample;
}

export const DeleteResearcherVoiceSampleButton = ({
  researcherVoiceSample,
}: DeleteResearcherVoiceSampleButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteResearcherVoiceSampleAction(researcherVoiceSample)}
      color="error"
    />
  );
};
