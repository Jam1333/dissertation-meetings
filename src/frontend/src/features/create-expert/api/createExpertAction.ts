"use server";

import { createExpert, CreateExpertRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createExpertAction = async (
  prevState: ProblemDetails | null,
  formData: FormData,
) => {
  const degree = formData.get("degree") as string;
  const phoneNumber = formData.get("phone-number") as string;
  const address = formData.get("address") as string;

  const request: CreateExpertRequest = {
    name: formData.get("name") as string,
    surname: formData.get("surname") as string,
    patronymic: formData.get("patronymic") as string,
    degree: degree == "" ? undefined : degree,
    phoneNumber: phoneNumber == "" ? undefined : phoneNumber,
    address: address == "" ? undefined : address,
  };

  let id: string;

  try {
    id = await createExpert(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  revalidatePath("experts");
  revalidatePath(`/experts/${id}`);

  redirect(`/experts/${id}`);
};
