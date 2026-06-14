"use server";

import {
  createDissertationMeetingResult,
  CreateDissertationMeetingResultRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createDissertationMeetingResultAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateDissertationMeetingResultRequest = {
    positiveVotes: Number(formData.get("positive-votes")),
    negativeVotes: Number(formData.get("negative-votes")),
    dissertationMeetingId: formData.get("dissertation-meeting-id") as string,
  };

  try {
    await createDissertationMeetingResult(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/dissertation-meetings/${request.dissertationMeetingId}`);

  redirect(`/dissertation-meetings/${request.dissertationMeetingId}`);
};
