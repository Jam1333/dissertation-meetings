"use server"

import { deleteExpertVoiceSample, ExpertVoiceSample } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteExpertVoiceSampleAction = async (expertVoiceSample: ExpertVoiceSample) => {
    try {
        await deleteExpertVoiceSample(expertVoiceSample.id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/expert-voice-sample/${expertVoiceSample.id}`);
    revalidatePath(`/experts/${expertVoiceSample.expertId}`);

    redirect(`/experts/${expertVoiceSample.expertId}`);

    return null;
}