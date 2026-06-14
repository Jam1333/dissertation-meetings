"use server";

import { ResearcherVoiceSample, toggleResearcherVoiceSampleIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleResearcherVoiceSampleIrrelevantAction = async (
  researcherVoiceSample: ResearcherVoiceSample,
) => {
  try {
    await toggleResearcherVoiceSampleIrrelevant(researcherVoiceSample.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/researcher-voice-samples/${researcherVoiceSample.id}`);
  revalidatePath(
    `/researcher-voice-samples?researcherId=${researcherVoiceSample.researcherId}`,
  );

  return null;
};
