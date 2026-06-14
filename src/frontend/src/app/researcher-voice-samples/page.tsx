import {
  getAllResearcherVoiceSamples,
  getResearcherById,
  Researcher,
  ResearcherVoiceSample,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ResearcherVoiceSamplesList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ResearcherVoiceSamplesPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);
  const researcherId = currentSearchParams["researcherId"] as string;

  let researcher: Researcher;

  try {
    researcher = await getResearcherById(researcherId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let researcherVoiceSamples: PagedList<ResearcherVoiceSample>;

  try {
    researcherVoiceSamples = await getAllResearcherVoiceSamples({
      ...defaultSearchParams,
      researcherId: researcherId,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={650}
      minWidth={355}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <ResearcherVoiceSamplesList
        researcher={researcher}
        researcherVoiceSamples={researcherVoiceSamples}
      />
    </Stack>
  );
}
