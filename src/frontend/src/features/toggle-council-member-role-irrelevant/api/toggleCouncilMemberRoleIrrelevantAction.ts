"use server"

import { toggleCouncilMemberRoleIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleCouncilMemberRoleIrrelevantAction = async (id: string) => {
    try {
        await toggleCouncilMemberRoleIrrelevant(id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath("/council-member-roles");
    revalidatePath(`/council-member-roles/${id}`);

    return null;
}