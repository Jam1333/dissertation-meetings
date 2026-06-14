"use server";

import { getApplicantDocumentFile } from "@/entities";
import { errorToProblemDetails } from "@/shared";

export const getApplicantDocumentFileAction = async (id: string) => {
  let file: Blob;

  try {
    file = await getApplicantDocumentFile(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  console.log(file);

  return file;
};
