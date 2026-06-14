"use server";

import {
  updateDissertationMeetingResult,
  UpdateDissertationMeetingResultRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateDissertationMeetingResultAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  console.log(formData);

  const id = formData.get("id") as string;

  const request: UpdateDissertationMeetingResultRequest = {
    positiveVotes: Number(formData.get("positive-votes")),
    negativeVotes: Number(formData.get("negative-votes")),
  };

  const dissertationMeetingId = formData.get(
    "dissertation-meeting-id",
  ) as string;

  try {
    await updateDissertationMeetingResult(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/dissertation-meetings/${dissertationMeetingId}`);

  redirect(`/dissertation-meetings/${dissertationMeetingId}`);
};
