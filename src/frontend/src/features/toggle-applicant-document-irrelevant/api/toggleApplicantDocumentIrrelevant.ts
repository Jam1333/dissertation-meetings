"use server"

import { ApplicantDocument, toggleApplicantDocumentIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleApplicantDocumentIrrelevantAction = async (
  applicantDocument: ApplicantDocument,
) => {
  try {
    await toggleApplicantDocumentIrrelevant(applicantDocument.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/applicants/${applicantDocument.applicantId}`);
  revalidatePath(`/applicant-documents/${applicantDocument.id}`);

  return null;
};
