"use server";

import {
  deleteSpecialityScienceBranch,
  SpecialityScienceBranch,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteSpecialityScienceBranchAction = async (
  specialityScienceBranch: SpecialityScienceBranch,
) => {
  try {
    await deleteSpecialityScienceBranch(specialityScienceBranch.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/speciality-science-branches/${specialityScienceBranch.id}`);
  revalidatePath(
    `/scientific-specialities/${specialityScienceBranch.scientificSpecialityId}`,
  );

  redirect(
    `/scientific-specialities/${specialityScienceBranch.scientificSpecialityId}`,
  );

  return null;
};
