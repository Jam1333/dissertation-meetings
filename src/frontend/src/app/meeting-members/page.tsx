import {
  DissertationMeeting,
  getAllMeetingMembers,
  getDissertationMeetingById,
  MeetingMember,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { MeetingMembersList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function MeetingMembersPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);
  const dissertationMeetingId = currentSearchParams[
    "dissertationMeetingId"
  ] as string;

  let dissertationMeeting: DissertationMeeting;

  try {
    dissertationMeeting = await getDissertationMeetingById(
      dissertationMeetingId,
    );
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let meetingMembers: PagedList<MeetingMember>;

  try {
    meetingMembers = await getAllMeetingMembers({
      ...defaultSearchParams,
      dissertationMeetingId,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={800}
      minWidth={355}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <MeetingMembersList
        dissertationMeeting={dissertationMeeting}
        meetingMembers={meetingMembers}
      />
    </Stack>
  );
}
