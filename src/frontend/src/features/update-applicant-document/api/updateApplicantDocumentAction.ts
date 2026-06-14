"use server";

import {
  updateApplicantDocument,
  UpdateApplicantDocumentRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateApplicantDocumentAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateApplicantDocumentRequest = {
    documentName: formData.get("document-name") as string,
  };

  try {
    await updateApplicantDocument(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/applicant-documents/${id}`);

  redirect(`/applicant-documents/${id}`);
};
