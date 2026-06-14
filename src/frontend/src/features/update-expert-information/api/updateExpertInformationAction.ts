"use server";

import {
  updateExpertInformation,
  UpdateExpertInformationRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails, stringOrDefault } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateExpertInformationAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateExpertInformationRequest = {
    name: formData.get("name") as string,
    surname: formData.get("surname") as string,
    patronymic: formData.get("patronymic") as string,
    degree: stringOrDefault(formData.get("degree") as string),
  };

  try {
    await updateExpertInformation(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/experts/${id}`);
  revalidatePath("/experts");

  redirect(`/experts/${id}`);
};
