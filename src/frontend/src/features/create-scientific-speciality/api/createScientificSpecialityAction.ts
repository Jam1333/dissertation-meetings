"use server";

import {
  createScientificSpeciality,
  CreateScientificSpecialtiyRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createScientificSpecialityAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateScientificSpecialtiyRequest = {
    cipher: formData.get("cipher") as string,
    name: formData.get("name") as string,
    scientificSpecialitiesGroupId: formData.get(
      "scientific-speciality-group-id",
    ) as string,
  };

  let id: string;

  try {
    id = await createScientificSpeciality(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/scientific-specialities/${id}`);
  revalidatePath(
    `/scientific-speciality-groups/${request.scientificSpecialitiesGroupId}`,
  );

  redirect(`/scientific-specialities/${id}`);
};
