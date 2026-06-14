"use server";

import { createApplicant, CreateApplicantRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createApplicantAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateApplicantRequest = {
    degree: formData.get("degree") as string,
    researcherId: formData.get("researcher-id") as string,
  };

  let id: string;

  try {
    id = await createApplicant(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/applicants/${id}`);
  revalidatePath(`/researchers/${request.researcherId}`);

  redirect(`/applicants/${id}`);
};
