"use server"

import { deleteScientificSpecialityGroup, ScientificSpecialityGroup } from "@/entities"
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteScientificSpecialityGroupAction = async (scientificSpecialityGroup: ScientificSpecialityGroup) => {
    try {
        await deleteScientificSpecialityGroup(scientificSpecialityGroup.id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/scientific-speciality-group/${scientificSpecialityGroup.id}`);
    revalidatePath(`/science-fields/${scientificSpecialityGroup.scienceFieldId}`);

    redirect(`/science-fields/${scientificSpecialityGroup.scienceFieldId}`);
}