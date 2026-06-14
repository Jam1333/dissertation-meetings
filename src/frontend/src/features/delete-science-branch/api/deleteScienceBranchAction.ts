"use server";

import { deleteScienceBranch } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteScienceBranchAction = async (id: string) => {
  try {
    await deleteScienceBranch(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/science-branches/${id}`);
  revalidatePath("/science-branches/");

  redirect("/science-branches/");

  return null;
};
