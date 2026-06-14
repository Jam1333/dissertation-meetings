"use server";

import {
  createSpecialityScienceBranch,
  CreateSpecialityScienceBranchRequest,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createSpecialityScienceBranchAction = async (
  scientificSpecialityId: string,
  scienceBranchId: string,
) => {
  const request: CreateSpecialityScienceBranchRequest = {
    scientificSpecialityId: scientificSpecialityId,
    scienceBranchId: scienceBranchId,
  };

  let id: string;

  try {
    id = await createSpecialityScienceBranch(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/speciality-science-branches/${id}`);
  revalidatePath(`/scientific-specialities/${scientificSpecialityId}`);

  redirect(`/speciality-science-branches/${id}`);

  return null;
};
