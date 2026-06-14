"use server";

import { CouncilMember, deleteCouncilMember } from "@/entities";
import { errorToProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const deleteCouncilMemberAction = async (
  councilMember: CouncilMember,
) => {
  try {
    await deleteCouncilMember(councilMember.id);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/council-members/${councilMember.id}`);

  redirect(`/council-members?councilId=${councilMember.councilId}`);

  return null;
};
