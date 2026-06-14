"use server";

import { createScienceBranch, CreateScienceBranchRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createScienceBranchAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateScienceBranchRequest = {
    name: formData.get("name") as string,
  };

  let id: string;

  try {
    id = await createScienceBranch(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/science-branches/${id}`);
  revalidatePath("/science-branches");

  redirect(`/science-branches/${id}`);
};
