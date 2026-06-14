"use server";

import { updateApplicant, UpdateApplicantRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateApplicantAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateApplicantRequest = {
    degree: formData.get("degree") as string,
  };

  try {
    await updateApplicant(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/applicants/${id}`);

  redirect(`/applicants/${id}`);
};
