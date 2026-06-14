"use server";

import {
  createApplicantDocument,
  CreateApplicantDocumentRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createApplicantDocumentAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateApplicantDocumentRequest = {
    documentName: formData.get("document-name") as string,
    file: formData.get("file") as Blob,
    applicantId: formData.get("applicant-id") as string,
  };

  let id: string;

  try {
    id = await createApplicantDocument(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/applicants/${request.applicantId}`);
  revalidatePath(`/applicant-documents/${id}`);

  redirect(`/applicant-documents/${id}`);
};
