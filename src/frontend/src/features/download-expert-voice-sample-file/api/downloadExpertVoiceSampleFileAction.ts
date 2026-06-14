"use server";

import { getExpertVoiceSampleFile } from "@/entities";
import { errorToProblemDetails } from "@/shared";

export const downloadExpertVoiceSampleFileAction = async (id: string) => {
  let file: Blob;

  try {
    file = await getExpertVoiceSampleFile(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  return file;
};
