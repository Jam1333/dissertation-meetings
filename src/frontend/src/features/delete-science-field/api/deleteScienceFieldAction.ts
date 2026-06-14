"use server"

import { deleteScienceField } from "@/entities";
import { errorToProblemDetails } from "@/shared"
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteScienceFieldAction = async (id: string) => {
    try {
        await deleteScienceField(id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/science-fields/${id}`);
    revalidatePath("/science-fields");
    
    redirect("/science-fields");

    return null;
}
