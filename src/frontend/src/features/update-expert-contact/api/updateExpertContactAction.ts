"use server";

import { updateExpertContact, UpdateExpertContactRequest } from "@/entities";
import {
  errorToProblemDetails,
  ProblemDetails,
  stringOrDefault,
} from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateExpertContactAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateExpertContactRequest = {
    phoneNumber: stringOrDefault(formData.get("phone-number") as string),
    address: stringOrDefault(formData.get("address") as string),
  };

  try {
    await updateExpertContact(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/experts/${id}`);
  revalidatePath("/experts");

  redirect(`/experts/${id}`);
};
