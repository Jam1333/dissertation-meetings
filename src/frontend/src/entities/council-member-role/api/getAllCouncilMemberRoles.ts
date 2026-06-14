import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { CouncilMemberRole } from "../model/types";

export interface GetAllCouncilMemberRolesRequest extends BaseGetRequest {
  searchTerm?: string;
}

export const getAllCouncilMemberRoles = async (
  request: GetAllCouncilMemberRolesRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<CouncilMemberRole>>(
    "/council-member-roles",
    { params: request },
  );

  return response.data;
};
