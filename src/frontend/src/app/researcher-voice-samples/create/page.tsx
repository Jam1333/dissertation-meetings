import { getResearcherById, Researcher } from "@/entities";
import { CreateResearcherVoiceSampleForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function CreateResearcherVoiceSamplePage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const researcherId = currentSearchParams["researcherId"] as string;

  let researcher: Researcher;

  try {
    researcher = await getResearcherById(researcherId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return <CreateResearcherVoiceSampleForm researcher={researcher} />;
}
