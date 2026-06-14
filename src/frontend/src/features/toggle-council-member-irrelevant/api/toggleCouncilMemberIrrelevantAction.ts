"use server";

import { toggleCouncilMemberIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const toggleCouncilMemberIrrelevantAction = async (id: string) => {
  try {
    await toggleCouncilMemberIrrelevant(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/council-members/${id}`);

  return null;
};
