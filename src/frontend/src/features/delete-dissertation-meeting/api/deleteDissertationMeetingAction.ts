"use server"

import { deleteDissertationMeeting, DissertationMeeting } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteDissertationMeetingAction = async (dissertationMeeting: DissertationMeeting) => {
    try {
        await deleteDissertationMeeting(dissertationMeeting.id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/council-specialities/${dissertationMeeting.councilSpecialityId}`);
    revalidatePath(`/dissertation-meetings/${dissertationMeeting.id}`);

    redirect(`/council-specialities/${dissertationMeeting.councilSpecialityId}`);
}