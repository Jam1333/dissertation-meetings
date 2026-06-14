"use server"

import { toggleCouncilIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleCouncilIrrelevantAction = async (id: string) => {
    try {
        await toggleCouncilIrrelevant(id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/councils/${id}`);
    revalidatePath("/councils");

    return null;
}