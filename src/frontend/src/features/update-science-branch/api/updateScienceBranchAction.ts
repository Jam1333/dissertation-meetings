"use server";

import { updateScienceBranch, UpdateScienceBranchRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateScienceBranchAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateScienceBranchRequest = {
    name: formData.get("name") as string,
  };

  try {
    await updateScienceBranch(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/science-branches/${id}`);
  revalidatePath("/science-branches");

  redirect(`/science-branches/${id}`);
};
