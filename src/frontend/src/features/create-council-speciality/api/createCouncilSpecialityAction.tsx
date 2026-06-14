"use server";

import {
  createCouncilSpeciality,
  CreateCouncilSpecialityRequest,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createCouncilSpecialityAction = async (
  councilId: string,
  specialityScienceBranchId: string,
) => {
  const request: CreateCouncilSpecialityRequest = {
    councilId,
    specialityScienceBranchId,
  };

  let id: string;

  try {
    id = await createCouncilSpeciality(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/council-specialities?councilId=${councilId}`);
  revalidatePath(`/council-specialities/${id}`);

  redirect(`/council-specialities/${id}`);

  return null;
};
