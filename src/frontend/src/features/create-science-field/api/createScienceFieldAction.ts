"use server";

import { createScienceField } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createScienceFieldAction = async (
  prevState: ProblemDetails | null,
  formData: FormData
) => {
  const cipher = formData.get("cipher") as string;
  const name = formData.get("name") as string;

  let scienceFieldId: string;

  try {
    scienceFieldId = await createScienceField({ cipher: cipher, name: name });
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath("/science-fields/");
  revalidatePath(`/science-fields/${scienceFieldId}`);

  redirect(`/science-fields/${scienceFieldId}`);
};
