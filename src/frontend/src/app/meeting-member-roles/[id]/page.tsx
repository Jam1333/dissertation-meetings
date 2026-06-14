import { getMeetingMemberRoleById, MeetingMemberRole } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { MeetingMemberRoleProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function MeetingMemberRolePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let meetingMemberRole: MeetingMemberRole;

  try {
    meetingMemberRole = await getMeetingMemberRoleById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={675}
      minWidth={325}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <MeetingMemberRoleProfile meetingMemberRole={meetingMemberRole} />
    </Stack>
  );
}
