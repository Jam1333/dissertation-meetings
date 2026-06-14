"use server"

import { createCouncil, CreateCouncilRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createCouncilAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateCouncilRequest = {
    cipher: formData.get("cipher") as string,
    name: formData.get("name") as string,
    address: formData.get("address") as string,
  };

  let id: string;

  try {
    id = await createCouncil(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/councils/${id}`);
  revalidatePath("/councils");

  redirect(`/councils/${id}`);
};
