"use server"

import { deleteCouncil } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteCouncilAction = async (id: string) => {
    try {
        await deleteCouncil(id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/councils/${id}`);
    revalidatePath("/councils");

    redirect("/councils");

    return null;
}