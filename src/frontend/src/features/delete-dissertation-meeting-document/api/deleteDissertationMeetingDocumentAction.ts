"use server";

import {
  deleteDissertationMeetingDocument,
  DissertationMeetingDocument,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteDissertationMeetingDocumentAction = async (
  dissertationMeetingDocument: DissertationMeetingDocument,
) => {
  try {
    await deleteDissertationMeetingDocument(dissertationMeetingDocument.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(
    `/dissertation-meeting-documents/${dissertationMeetingDocument.id}`,
  );
  revalidatePath(
    `/dissertation-meeting-documents?dissertationMeetingId=${dissertationMeetingDocument.dissertationMeetingId}`,
  );

  redirect(
    `/dissertation-meeting-documents?dissertationMeetingId=${dissertationMeetingDocument.dissertationMeetingId}`,
  );
};
