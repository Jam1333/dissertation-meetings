"use server";

import { updateScienceField } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateScienceFieldAction = async (
  prevState: ProblemDetails | null,
  formData: FormData
) => {
  const id = formData.get("id") as string;
  const name = formData.get("name") as string;

  try {
    await updateScienceField({ id: id, name: name });
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/science-fields/${id}`);
  revalidatePath("/science-fields");

  redirect(`/science-fields/${id}`);

  return null;
};
