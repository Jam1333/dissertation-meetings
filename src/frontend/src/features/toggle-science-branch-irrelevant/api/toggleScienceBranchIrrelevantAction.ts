"use server";

import { toggleScienceBranchIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleScienceBranchIrrelevantAcion = async (id: string) => {
  try {
    await toggleScienceBranchIrrelevant(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/science-branches/${id}`);
  revalidatePath("/science-branches");

  return null;
};
