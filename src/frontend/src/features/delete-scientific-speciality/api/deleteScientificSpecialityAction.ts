"use server"

import { deleteScientificSpeciality, ScientificSpeciality } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteScientificSpecialityAction = async (scientificSpeciality: ScientificSpeciality) => {
    try {
        await deleteScientificSpeciality(scientificSpeciality.id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/scientific-speciality/${scientificSpeciality.id}`);
    revalidatePath(`/scientific-speciality-groups/${scientificSpeciality.scientificSpecialitiesGroupId}`);

    redirect(`/scientific-speciality-groups/${scientificSpeciality.scientificSpecialitiesGroupId}`);

    return null;
}