"use server"

import { createDissertationMeeting, CreateDissertationMeetingRequest } from "@/entities"
import { errorToProblemDetails, ProblemDetails } from "@/shared"
import { revalidatePath } from "next/cache"
import { redirect } from "next/navigation"

export const createDissertationMeetingAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const request: CreateDissertationMeetingRequest = {
        topic: formData.get("topic") as string,
        dissertationType: formData.get("dissertation-type") as string,
        defencePlace: formData.get("defence-place") as string,
        applicantId: formData.get("applicant-id") as string,
        councilSpecialityId: formData.get("council-speciality-id") as string,
        defenceDateTime: new Date(formData.get("defence-date-time") as string).toISOString(),
    }

    console.log(request);

    let id: string;

    try {
        id = await createDissertationMeeting(request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/council-specialities/${request.councilSpecialityId}`);
    revalidatePath(`/dissertation-meetings/${id}`);

    redirect(`/dissertation-meetings/${id}`);
}