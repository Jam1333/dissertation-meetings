import { ExpertVoiceSample, getExpertVoiceSampleById } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { ExpertVoiceSampleProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ExpertVoiceSamplePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let expertVoiceSample: ExpertVoiceSample;

  try {
    expertVoiceSample = await getExpertVoiceSampleById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={700}
      minWidth={350}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <ExpertVoiceSampleProfile expertVoiceSample={expertVoiceSample} />
    </Stack>
  );
}
