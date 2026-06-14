"use server";

import { MeetingMember, toggleMeetingMemberIrrelevant } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";

export const toggleMeetingMemberIrrelevantAction = async (
  meetingMember: MeetingMember,
) => {
  try {
    await toggleMeetingMemberIrrelevant(meetingMember.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/meeting-members/${meetingMember.id}`);
  revalidatePath(
    `/meeting-members?dissertationMeetingId=${meetingMember.dissertationMeetingId}`,
  );

  return null;
};
