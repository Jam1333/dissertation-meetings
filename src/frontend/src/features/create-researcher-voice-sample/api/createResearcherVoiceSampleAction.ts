"use server"

import { createResearcherVoiceSample, CreateResearcherVoiceSampleRequest } from "@/entities"
import { errorToProblemDetails, ProblemDetails } from "@/shared"
import { revalidatePath } from "next/cache"
import { redirect } from "next/navigation"

export const createResearcherVoiceSampleAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const request: CreateResearcherVoiceSampleRequest = {
        researcherId: formData.get("researcher-id") as string,
        file: formData.get("file") as Blob, 
    }

    let id: string;

    try {
        id = await createResearcherVoiceSample(request); 
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/researcher-voice-samples?researcherId=${request.researcherId}`);
    revalidatePath(`/researcher-voice-samples/${id}`);

    redirect(`/researcher-voice-samples/${id}`);
}
