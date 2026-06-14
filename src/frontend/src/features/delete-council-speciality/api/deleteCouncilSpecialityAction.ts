"use server";

import { CouncilSpeciality, deleteCouncilSpeciality } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteCouncilSpecialityAction = async (
  councilSpeciality: CouncilSpeciality,
) => {
  try {
    await deleteCouncilSpeciality(councilSpeciality.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(
    `/council-specialities?councilId=${councilSpeciality.councilId}`,
  );
  revalidatePath(`/council-specialities/${councilSpeciality.id}`);

  redirect(`/council-specialities?councilId=${councilSpeciality.councilId}`);

  return null;
};
