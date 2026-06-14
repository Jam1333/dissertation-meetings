"use server";

import { deleteResearcher } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteResearcherAction = async (id: string) => {
  try {
    await deleteResearcher(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/researchers/${id}`);
  revalidatePath("/researchers");

  redirect("/researchers");

  return null;
};
