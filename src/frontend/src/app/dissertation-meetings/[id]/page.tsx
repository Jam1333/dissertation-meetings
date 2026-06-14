import { DissertationMeeting, getDissertationMeetingById } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { DissertationMeetingProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function DissertationMeetingPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let dissertationMeeting: DissertationMeeting;

  try {
    dissertationMeeting = await getDissertationMeetingById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={850}
      minWidth={350}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <DissertationMeetingProfile dissertationMeeting={dissertationMeeting} />
    </Stack>
  );
}
