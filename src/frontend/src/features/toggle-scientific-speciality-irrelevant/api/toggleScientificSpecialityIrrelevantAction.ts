"use server";

import {
  ScientificSpeciality,
  toggleScientificSpecialityIrrelevant,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleScientificSpecialityIrrelevantAction = async (
  scientificSpeciality: ScientificSpeciality,
) => {
  try {
    await toggleScientificSpecialityIrrelevant(scientificSpeciality.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/scientific-specialities/${scientificSpeciality.id}`);
  revalidatePath(
    `/scientific-speciality-groups/${scientificSpeciality.scientificSpecialitiesGroupId}`,
  );

  return null;
};
