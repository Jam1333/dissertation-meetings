"use server";

import {
  updateScientificSpeciality,
  UpdateScientificSpecialityRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateScientificSpecialityAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateScientificSpecialityRequest = {
    name: formData.get("name") as string,
  };

  try {
    await updateScientificSpeciality(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/scientific-specialities/${id}`);

  redirect(`/scientific-specialities/${id}`);
};
