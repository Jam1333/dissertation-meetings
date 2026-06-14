"use server";

import { CouncilSpeciality, toggleCouncilSpecialityIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleCouncilSpecialityIrrelevantAction = async (
  councilSpeciality: CouncilSpeciality,
) => {
  try {
    await toggleCouncilSpecialityIrrelevant(councilSpeciality.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(
    `/council-specialities?councilId=${councilSpeciality.councilId}`,
  );
  revalidatePath(`/council-specialities/${councilSpeciality.id}`);

  return null;
};
