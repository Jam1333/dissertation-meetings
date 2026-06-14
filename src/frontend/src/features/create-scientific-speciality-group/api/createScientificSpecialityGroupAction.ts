"use server"

import {
  createScientificSpecialityGroup,
  CreateScientificSpecialityGroupRequest,
} from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createScientificSpecialityGroupAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const request: CreateScientificSpecialityGroupRequest = {
    cipher: formData.get("cipher") as string,
    name: formData.get("name") as string,
    scienceFieldId: formData.get("scienceFieldId") as string,
  };

  let id: string;

  try {
    id = await createScientificSpecialityGroup(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath(`/scientific-speciality-groups/${id}`);
  revalidatePath(`/science-fields/${request.scienceFieldId}`);

  redirect(`/scientific-speciality-groups/${id}`);
};
