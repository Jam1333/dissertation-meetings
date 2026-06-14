"use server"

import { createCouncilMember, CreateCouncilMemberRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createCouncilMemberAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const request: CreateCouncilMemberRequest = {
        expertId: formData.get("expert-id") as string,
        councilId: formData.get("council-id") as string,
        councilMemberRoleId: formData.get("council-member-role-id") as string,
    }

    let id: string;

    try {
        id = await createCouncilMember(request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/council-members/${id}`);

    redirect(`/council-members/${id}`);
}