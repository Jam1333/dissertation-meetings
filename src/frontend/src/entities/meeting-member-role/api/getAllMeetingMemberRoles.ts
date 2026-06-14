import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { MeetingMemberRole } from "../model/types";

export interface GetAllMeetingMemberRolesRequest extends BaseGetRequest {
  searchTerm?: string;
}

export const getAllMeetingMemberRoles = async (
  request: GetAllMeetingMemberRolesRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<MeetingMemberRole>>(
    "/meeting-member-roles",
    { params: request },
  );

  return response.data;
};
