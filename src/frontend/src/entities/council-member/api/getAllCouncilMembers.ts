import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { CouncilMember } from "../model/types";

export interface GetAllCouncilMembersRequest extends BaseGetRequest {
  expertId?: string;
  councilId?: string;
  councilMemberRoleId?: string;
}

export const getAllCouncilMembers = async (
  request: GetAllCouncilMembersRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<CouncilMember>>(
    "/council-members",
    { params: request },
  );

  return response.data;
};
