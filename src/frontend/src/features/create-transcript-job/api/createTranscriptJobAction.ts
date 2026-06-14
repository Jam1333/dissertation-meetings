"use server";

import { createTranscriptJob, CreateTranscriptJobRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createTranscriptJobAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateTranscriptJobRequest = {
    audio: formData.get("audio") as Blob,
    withTextUpgrade: Boolean(formData.get("with-text-upgrade")),
    withSpeakerAssignation: Boolean(formData.get("with-speaker-assignation")),
    dissertationMeetingId: formData.get("dissertation-meeting-id") as string,
  };

  let id: string;

  try {
    id = await createTranscriptJob(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(
    `/transcript-jobs?dissertationMeetingId=${request.dissertationMeetingId}`,
  );
  revalidatePath(`/transcript-jobs/${id}`);

  redirect(`/transcript-jobs/${id}`);
};
