"use server"

import { deleteCouncilMemberRole } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteCouncilMemberRoleAction = async (id: string) => {
    try {
        await deleteCouncilMemberRole(id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath("/council-member-roles");
    revalidatePath(`/council-member-roles/${id}`);

    redirect("/council-member-roles");

    return null;
}