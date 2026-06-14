"use server";

import { toggleSpecialityScienceBranchIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleSpecialityScienceBranchIrrelevantAction = async (
  id: string,
) => {
  try {
    await toggleSpecialityScienceBranchIrrelevant(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/speciality-science-branches/${id}`);

  return null;
};
