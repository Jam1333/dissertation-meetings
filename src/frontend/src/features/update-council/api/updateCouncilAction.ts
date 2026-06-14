"use server";

import { updateCouncil, UpdateCouncilRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateCouncilAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateCouncilRequest = {
    cipher: formData.get("cipher") as string,
    name: formData.get("name") as string,
    address: formData.get("address") as string,
  };

  try {
    await updateCouncil(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/councils/${id}`);
  revalidatePath("/councils");

  redirect(`/councils/${id}`);
};
