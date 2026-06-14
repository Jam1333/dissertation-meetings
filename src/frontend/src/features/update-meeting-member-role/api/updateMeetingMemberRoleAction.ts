"use server";

import {
  updateMeetingMemberRole,
  UpdateMeetingMemberRoleRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateMeetingMemberRoleAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateMeetingMemberRoleRequest = {
    name: formData.get("name") as string,
  };

  try {
    await updateMeetingMemberRole(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath("/meeting-member-roles");
  revalidatePath(`/meeting-member-roles/${id}`);

  redirect(`/meeting-member-roles/${id}`);
};
