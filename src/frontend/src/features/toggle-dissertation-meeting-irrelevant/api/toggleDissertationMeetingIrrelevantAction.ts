"use server"

import { DissertationMeeting, toggleDissertationMeetingIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleDissertationMeetingIrrelevantAction = async (dissertationMeeting: DissertationMeeting) => {
    try {
        await toggleDissertationMeetingIrrelevant(dissertationMeeting.id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/council-specialities/${dissertationMeeting.councilSpecialityId}`);
    revalidatePath(`/dissertation-meetings/${dissertationMeeting.id}`);

    return null;
}