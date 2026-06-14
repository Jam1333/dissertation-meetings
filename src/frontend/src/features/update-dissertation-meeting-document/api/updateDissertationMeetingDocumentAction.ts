"use server";

import {
  updateDissertationMeetingDocument,
  UpdateDissertationMeetingDocumentRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateDissertationMeetingDocumentAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateDissertationMeetingDocumentRequest = {
    documentName: formData.get("document-name") as string,
  };

  try {
    await updateDissertationMeetingDocument(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/dissertation-meeting-documents/${id}`);

  redirect(`/dissertation-meeting-documents/${id}`);
};
