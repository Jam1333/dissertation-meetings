"use server";

import { updateMeetingMember, UpdateMeetingMemberRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const updateMeetingMemberAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const id = formData.get("id") as string;

  const request: UpdateMeetingMemberRequest = {
    participationStatus: formData.get("participation-status") as string,
    presenceStatus: formData.get("presence-status") as string,
  };

  try {
    await updateMeetingMember(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/meeting-members/${id}`);

  redirect(`/meeting-members/${id}`);
};
