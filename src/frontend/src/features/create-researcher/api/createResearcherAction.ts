"use server";

import { createResearcher, CreateResearcherRequest } from "@/entities";
import {
  errorToProblemDetails,
  ProblemDetails,
  stringOrDefault,
} from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createResearcherAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateResearcherRequest = {
    name: formData.get("name") as string,
    surname: formData.get("surname") as string,
    patronymic: formData.get("patronymic") as string,
    phoneNumber: stringOrDefault(formData.get("phone-number") as string),
    address: stringOrDefault(formData.get("address") as string),
  };

  let id: string;

  try {
    id = await createResearcher(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath("researchers");
  revalidatePath(`/researchers/${id}`);

  redirect(`/researchers/${id}`);
};
