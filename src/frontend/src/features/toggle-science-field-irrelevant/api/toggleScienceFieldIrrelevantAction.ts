"use server";

import { toggleScienceFieldIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleScienceFieldIrrelevantAction = async (id: string) => {
  try {
    await toggleScienceFieldIrrelevant(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath("/science-fields");
  revalidatePath(`/science-fields/${id}`);

  return null;
};
