import { getMeetingMemberById, MeetingMember } from "@/entities";
import { UpdateMeetingMemberForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateMeetingMemberPage({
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

  return <UpdateMeetingMemberForm meetingMember={meetingMember} />;
}
