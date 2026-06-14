import { getAxiosInstance } from "@/shared";

export interface CreateCouncilMemberRequest {
  expertId: string;
  councilId: string;
  councilMemberRoleId: string;
}

export const createCouncilMember = async (
  request: CreateCouncilMemberRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.post<string>(
    "/council-members",
    request,
  );

  return response.data;
};
