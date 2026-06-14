"use server";

import { getTranscriptJobTranscriptFile } from "@/entities";
import { errorToProblemDetails } from "@/shared";

export const downloadTranscriptJobFile = async (
  id: string,
  isDebug: boolean,
) => {
  let file: Blob;

  try {
    file = await getTranscriptJobTranscriptFile(id, isDebug);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  return file;
};
