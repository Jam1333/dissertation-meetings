"use server"

import { createCouncilMemberRole, CreateCouncilMemberRoleRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createCouncilMemberRoleAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const request: CreateCouncilMemberRoleRequest = {
        name: formData.get("name") as string,
    }

    let id: string;

    try {
        id = await createCouncilMemberRole(request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath("/council-member-roles");
    revalidatePath(`/council-member-roles/${id}`);

    redirect(`/council-member-roles/${id}`);
}