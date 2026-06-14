"use server"

import { ScientificSpecialityGroup, toggleScientificSpecialityGroupIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleScientificSpecialityGroupIrrelevantAction = async (scientificSpecialityGroup: ScientificSpecialityGroup) => {
    try {
        await toggleScientificSpecialityGroupIrrelevant(scientificSpecialityGroup.id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/scientific-speciality-groups/${scientificSpecialityGroup.id}`);
    revalidatePath(`/science-fields/${scientificSpecialityGroup.scienceFieldId}`);

    return null;
}