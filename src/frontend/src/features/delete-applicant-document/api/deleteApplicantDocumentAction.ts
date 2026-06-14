"use server"

import { ApplicantDocument, deleteApplicantDocument } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteApplicantDocumentAction = async (
  applicantDocument: ApplicantDocument,
) => {
  try {
    await deleteApplicantDocument(applicantDocument.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/applicants/${applicantDocument.applicantId}`);
  revalidatePath(`/applicant-documents/${applicantDocument.id}`);

  redirect(`/applicants/${applicantDocument.applicantId}`);

  return null;
};
