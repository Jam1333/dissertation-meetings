"use server";

import {
  updateResearcherInformation,
  UpdateResearcherInformationRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateResearcherInformationAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateResearcherInformationRequest = {
    name: formData.get("name") as string,
    surname: formData.get("surname") as string,
    patronymic: formData.get("patronymic") as string,
  };

  try {
    await updateResearcherInformation(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/researchers/${id}`);
  revalidatePath("/researchers");

  redirect(`/researchers/${id}`);
};
