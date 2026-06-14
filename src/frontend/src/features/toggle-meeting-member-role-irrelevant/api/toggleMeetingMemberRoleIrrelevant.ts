"use server";

import { toggleMeetingMemberRoleIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleMeetingMemberRoleIrrelevantAction = async (id: string) => {
  try {
    await toggleMeetingMemberRoleIrrelevant(id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath("/meeting-member-roles");
  revalidatePath(`/meeting-member-roles/${id}`);

  return null;
};
