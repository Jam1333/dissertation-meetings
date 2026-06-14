"use server";

import { toggleExpertIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleExpertIrrelevantAction = async (id: string) => {
  try {
    await toggleExpertIrrelevant(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/experts/${id}`);
  revalidatePath("/experts");

  return null;
};
