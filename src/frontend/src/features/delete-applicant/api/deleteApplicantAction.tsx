"use server";

import { Applicant, deleteApplicant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteApplicantAction = async (applicant: Applicant) => {
  try {
    await deleteApplicant(applicant.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/applicants/${applicant.id}`);
  revalidatePath(`/researchers/${applicant.researcher}`);

  redirect(`/researchers/${applicant.researcher.id}`);

  return null;
};
