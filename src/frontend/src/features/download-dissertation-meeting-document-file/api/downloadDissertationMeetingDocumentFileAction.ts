"use server";

import { getDissertationMeetingDocumentFile } from "@/entities";
import { errorToProblemDetails } from "@/shared";

export const downloadDissertationMeetingDocumentFileAction = async (id: string) => {
  let file: Blob;

  try {
    file = await getDissertationMeetingDocumentFile(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  return file;
};
