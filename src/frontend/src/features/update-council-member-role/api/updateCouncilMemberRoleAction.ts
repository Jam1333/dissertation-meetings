"use server"

import { updateCouncilMemberRole, UpdateCouncilMemberRoleRequest } from "@/entities"
import { errorToProblemDetails, ProblemDetails } from "@/shared"
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateCouncilMemberRoleAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const id = formData.get("id") as string;

    const request: UpdateCouncilMemberRoleRequest = {
        name: formData.get("name") as string,
    }

    try {
        await updateCouncilMemberRole(id, request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath("/council-member-roles");
    revalidatePath(`/council-member-roles`);

    redirect(`/council-member-roles/${id}`);
}