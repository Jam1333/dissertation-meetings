"use server";

import { deleteExpert } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteExpertAction = async (id: string) => {
  try {
    await deleteExpert(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/experts/${id}`);
  revalidatePath("/experts");

  redirect("/experts");

  return null;
};
