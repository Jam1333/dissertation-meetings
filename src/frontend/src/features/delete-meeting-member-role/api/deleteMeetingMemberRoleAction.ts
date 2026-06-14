"use server";

import { deleteMeetingMemberRole } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteMeetingMemberRoleAction = async (id: string) => {
  try {
    await deleteMeetingMemberRole(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath("/meeting-member-roles");
  revalidatePath(`/meeting-member-roles/${id}`);

  redirect("/meeting-member-roles");

  return null;
};
