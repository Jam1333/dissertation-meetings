import { getAllMeetingMemberRoles, MeetingMemberRole } from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { MeetingMemberRolesList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function MeetingMemberRolesPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let meetingMemberRoles: PagedList<MeetingMemberRole>;

  try {
    meetingMemberRoles = await getAllMeetingMemberRoles(defaultSearchParams);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={675}
      minWidth={355}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <MeetingMemberRolesList
        meetingMemberRoles={meetingMemberRoles}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
