import { getTranscriptJobById, TranscriptJob } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { TranscriptJobProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function TranscriptJobPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let transcriptJob: TranscriptJob;

  try {
    transcriptJob = await getTranscriptJobById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={750}
      minWidth={340}
      width={"65vw"}
      direction={"column"}
      spacing={2}
    >
      <TranscriptJobProfile transcriptJob={transcriptJob} />
    </Stack>
  );
}
