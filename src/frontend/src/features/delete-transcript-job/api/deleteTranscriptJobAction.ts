"use server";

import { deleteTranscriptJob, TranscriptJob } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteTranscriptJobAction = async (
  transcriptJob: TranscriptJob,
) => {
  try {
    await deleteTranscriptJob(transcriptJob.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/transcript-jobs/${transcriptJob.id}`);
  revalidatePath(
    `/transcript-jobs?dissertationMeetingId=${transcriptJob.dissertationMeetingId}`,
  );

  redirect(
    `/transcript-jobs?dissertationMeetingId=${transcriptJob.dissertationMeetingId}`,
  );

  return null;
};
