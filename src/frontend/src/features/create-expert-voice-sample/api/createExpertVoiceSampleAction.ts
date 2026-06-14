"use server"

import { createExpertVoiceSample, CreateExpertVoiceSample } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createExpertVoiceSampleAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const request: CreateExpertVoiceSample = {
        expertId: formData.get("expert-id") as string,
        file: formData.get("file") as Blob,
    };

    let id: string;

    try {
        id = await createExpertVoiceSample(request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/expert-voice-samples/${id}`);

    redirect(`/expert-voice-samples/${id}`);
}