"use server";

import {
  createMeetingMemberRole,
  CreateMeetingMemberRoleRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createMeetingMemberRoleAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateMeetingMemberRoleRequest = {
    name: formData.get("name") as string,
  };

  let id: string;

  try {
    id = await createMeetingMemberRole(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath("/meeting-member-roles");
  revalidatePath(`/meeting-member-roles/${id}`);

  redirect(`/meeting-member-roles/${id}`);
};
