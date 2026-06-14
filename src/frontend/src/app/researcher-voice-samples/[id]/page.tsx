import {
  getResearcherVoiceSampleById,
  ResearcherVoiceSample,
} from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { ResearcherVoiceSampleProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ResearcherVoiceSamplePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let researcherVoiceSample: ResearcherVoiceSample;

  try {
    researcherVoiceSample = await getResearcherVoiceSampleById(id);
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
      <ResearcherVoiceSampleProfile
        researcherVoiceSample={researcherVoiceSample}
      />
    </Stack>
  );
}
