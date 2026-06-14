import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { MeetingMember } from "../model/types";

export interface GetAllMeetingMembersRequest extends BaseGetRequest {
  dissertationMeetingId?: string;
  councilMemberId?: string;
  meetingMemberRoleId?: string;
}

export const getAllMeetingMembers = async (
  request: GetAllMeetingMembersRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<MeetingMember>>(
    "/meeting-members",
    { params: request },
  );

  return response.data;
};
