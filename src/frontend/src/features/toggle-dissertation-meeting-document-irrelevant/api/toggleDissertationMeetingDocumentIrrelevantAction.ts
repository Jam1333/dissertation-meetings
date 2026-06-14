"use server";

import {
  DissertationMeetingDocument,
  toggleDissertationMeetingDocumentIrrelevant,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleDissertationMeetingDocumentIrrelevantAction = async (
  dissertationMeetingDocument: DissertationMeetingDocument,
) => {
  try {
    await toggleDissertationMeetingDocumentIrrelevant(dissertationMeetingDocument.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(
    `/dissertation-meeting-documents/${dissertationMeetingDocument.id}`,
  );
  revalidatePath(
    `/dissertation-meeting-documents?dissertationMeetingId=${dissertationMeetingDocument.dissertationMeetingId}`,
  );

  return null;
};
