import { getAxiosInstance } from "@/shared";

export interface CreateMeetingMemberRequest {
  dissertationMeetingId: string;
  councilMemberId: string;
  meetingMemberRoleId: string;
  participationStatus: string;
  presenceStatus: string;
}

export const createMeetingMember = async (
  request: CreateMeetingMemberRequest,
) => {
  console.log(request);

  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.post<string>(
    "/meeting-members",
    request,
  );

  return response.data;
};
