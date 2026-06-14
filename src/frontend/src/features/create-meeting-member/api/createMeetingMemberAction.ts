"use server"

import { createMeetingMember, CreateMeetingMemberRequest } from "@/entities"
import { errorToProblemDetails, ProblemDetails } from "@/shared"
import { revalidatePath } from "next/cache"
import { redirect } from "next/navigation"

export const createMeetingMemberAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const request: CreateMeetingMemberRequest = {
        dissertationMeetingId: formData.get("dissertation-meeting-id") as string,
        councilMemberId: formData.get("council-member-id") as string,
        meetingMemberRoleId: formData.get("meeting-member-role-id") as string,
        participationStatus: formData.get("participation-status") as string,
        presenceStatus: formData.get("presence-status") as string,
    }

    let id: string;

    try {
        id = await createMeetingMember(request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/meeting-members?dissertationMeetingId=${request.dissertationMeetingId}`);
    revalidatePath(`/meeting-members/${id}`);

    redirect(`/meeting-members/${id}`);
}