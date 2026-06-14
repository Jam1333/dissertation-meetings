"use server";

import { deleteResearcherVoiceSample, ResearcherVoiceSample } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteResearcherVoiceSampleAction = async (
  researcherVoiceSample: ResearcherVoiceSample,
) => {
  try {
    await deleteResearcherVoiceSample(researcherVoiceSample.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/researcher-voice-samples/${researcherVoiceSample.id}`);
  revalidatePath(
    `/researcher-voice-samples?researcherId=${researcherVoiceSample.researcherId}`,
  );

  redirect(
    `/researcher-voice-samples?researcherId=${researcherVoiceSample.researcherId}`,
  );

  return null;
};
