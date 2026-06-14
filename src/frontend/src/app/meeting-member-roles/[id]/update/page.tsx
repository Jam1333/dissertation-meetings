import { getMeetingMemberRoleById, MeetingMemberRole } from "@/entities";
import { UpdateMeetingMemberRoleForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateMeetingMemberRolePage({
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

  return <UpdateMeetingMemberRoleForm meetingMemberRole={meetingMemberRole} />;
}
