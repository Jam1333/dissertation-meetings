"use server";

import { toggleResearcherIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleResearcherIrrelevantAction = async (id: string) => {
  try {
    await toggleResearcherIrrelevant(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/researchers/${id}`);
  revalidatePath("/researchers");

  return null;
};
