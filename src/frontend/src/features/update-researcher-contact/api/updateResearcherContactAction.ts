"use server";

import { updateResearcherContact, UpdateResearcherContactRequest } from "@/entities";
import {
  errorToProblemDetails,
  ProblemDetails,
  stringOrDefault,
} from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateResearcherContactAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateResearcherContactRequest = {
    phoneNumber: stringOrDefault(formData.get("phone-number") as string),
    address: stringOrDefault(formData.get("address") as string),
  };

  try {
    await updateResearcherContact(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/researchers/${id}`);
  revalidatePath("/researchers");

  redirect(`/researchers/${id}`);
};
