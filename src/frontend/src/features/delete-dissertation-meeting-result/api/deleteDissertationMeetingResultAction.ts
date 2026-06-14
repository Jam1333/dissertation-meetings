"use server";

import {
  deleteDissertationMeetingResult,
  DissertationMeetingResult,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const deleteDissertationMeetingResultAction = async (
  dissertationMeetingResult: DissertationMeetingResult,
) => {
  try {
    await deleteDissertationMeetingResult(dissertationMeetingResult.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(
    `/dissertation-meetings/${dissertationMeetingResult.dissertationMeetingId}`,
  );

  return null;
};
