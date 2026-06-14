"use server"

import { toggleTranscriptJobIrrelevant, TranscriptJob } from "@/entities"
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleTranscriptJobIrrelevantAction = async (transcriptJob: TranscriptJob) => {
      try {
        await toggleTranscriptJobIrrelevant(transcriptJob.id);
      } catch (error) {
        return errorToProblemDetails(error);
      }
    
      revalidatePath(`/transcript-jobs/${transcriptJob.id}`);
      revalidatePath(
        `/transcript-jobs?dissertationMeetingId=${transcriptJob.dissertationMeetingId}`,
      );
    
      return null;
}