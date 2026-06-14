"use server"

import { updateScientificSpecialityGroup, UpdateScientificSpecialityGroupRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateScientificSpecialityGroupAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const id = formData.get("id") as string;

    const request: UpdateScientificSpecialityGroupRequest = {
        name: formData.get("name") as string,
    }

    try {
        await updateScientificSpecialityGroup(id, request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/scientific-speciality-groups/${id}`);

    redirect(`/scientific-speciality-groups/${id}`);
}