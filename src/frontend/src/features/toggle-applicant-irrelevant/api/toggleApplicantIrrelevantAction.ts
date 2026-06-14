"use server";

import { Applicant, toggleApplicantIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleApplicantIrrelevantAction = async (applicant: Applicant) => {
  try {
    await toggleApplicantIrrelevant(applicant.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/applicants/${applicant.id}`);
  revalidatePath(`/researchers/${applicant.researcher}`);

  return null;
};
