import {
  CouncilMember,
  DissertationMeeting,
  getAllCouncilMembers,
  getAllMeetingMemberRoles,
  getCouncilMemberById,
  getDissertationMeetingById,
  getMeetingMemberRoleById,
  MeetingMemberRole,
} from "@/entities";
import { CreateMeetingMemberForm } from "@/features";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";

export default async function CreateMeetingMemberPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  const dissertationMeetingId = currentSearchParams[
    "dissertationMeetingId"
  ] as string;
  const councilMemberId = currentSearchParams["councilMemberId"] as
    | string
    | undefined;
  const meetingMemberRoleId = currentSearchParams["meetingMemberRoleId"] as
    | string
    | undefined;

  let dissertationMeeting: DissertationMeeting;

  try {
    dissertationMeeting = await getDissertationMeetingById(
      dissertationMeetingId,
    );
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let councilMember: CouncilMember | undefined;
  let councilMembers: PagedList<CouncilMember> | undefined;

  try {
    if (councilMemberId) {
      councilMember = await getCouncilMemberById(councilMemberId);
    } else {
      councilMembers = await getAllCouncilMembers({
        ...defaultSearchParams,
        councilId: dissertationMeeting.councilSpeciality.councilId,
      });
    }
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let meetingMemberRole: MeetingMemberRole | undefined;
  let meetingMemberRoles: PagedList<MeetingMemberRole> | undefined;

  try {
    if (meetingMemberRoleId) {
      meetingMemberRole = await getMeetingMemberRoleById(meetingMemberRoleId);
    } else if (councilMember) {
      meetingMemberRoles = await getAllMeetingMemberRoles({
        ...defaultSearchParams,
      });
    }
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <CreateMeetingMemberForm
      dissertationMeeting={dissertationMeeting}
      councilMembers={councilMembers}
      councilMember={councilMember}
      meetingMemberRoles={meetingMemberRoles}
      meetingMemberRole={meetingMemberRole}
      searchTerm={defaultSearchParams.searchTerm}
    />
  );
}
