"use server";

import { deleteMeetingMember, MeetingMember } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteMeetingMemberAction = async (
  meetingMember: MeetingMember,
) => {
  try {
    await deleteMeetingMember(meetingMember.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/meeting-members/${meetingMember.id}`);
  revalidatePath(
    `/meeting-members?dissertationMeetingId=${meetingMember.dissertationMeetingId}`,
  );

  redirect(
    `/meeting-members?dissertationMeetingId=${meetingMember.dissertationMeetingId}`,
  );

  return null;
};
