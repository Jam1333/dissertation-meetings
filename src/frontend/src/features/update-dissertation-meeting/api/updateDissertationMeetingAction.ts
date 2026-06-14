"use server"

import { updateDissertationMeeting, UpdateDissertationMeetingRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared"
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateDissertationMeetingAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const id = formData.get("id") as string;

    const request: UpdateDissertationMeetingRequest = {
        topic: formData.get("topic") as string,
        dissertationType: formData.get("dissertation-type") as string,
        defencePlace: formData.get("defence-place") as string,
        defenceDateTime: new Date(formData.get("defence-date-time") as string).toISOString(),
    }

    try {
        await updateDissertationMeeting(id, request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/dissertation-meetings/${id}`);

    redirect(`/dissertation-meetings/${id}`);
}