"use server";

import { toggleExpertVoiceSampleIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleExpertVoiceSampleIrrelevantAction = async (id: string) => {
  try {
    await toggleExpertVoiceSampleIrrelevant(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/expert-voice-samples/${id}`);

  return null;
};
