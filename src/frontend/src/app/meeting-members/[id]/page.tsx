import { getMeetingMemberById, MeetingMember } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { MeetingMemberProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function MeetingMemberPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let meetingMember: MeetingMember;

  try {
    meetingMember = await getMeetingMemberById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={700}
      minWidth={355}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <MeetingMemberProfile meetingMember={meetingMember} />
    </Stack>
  );
}
