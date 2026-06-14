import { Expert, getExpertById } from "@/entities";
import { CreateExpertVoiceSampleForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function CreateExpertVoiceSamplePage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const expertId = currentSearchParams["expertId"] as string;

  let expert: Expert;

  try {
    expert = await getExpertById(expertId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return <CreateExpertVoiceSampleForm expert={expert} />;
}
