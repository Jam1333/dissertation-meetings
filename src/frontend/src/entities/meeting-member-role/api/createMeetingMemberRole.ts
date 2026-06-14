import { getAxiosInstance } from "@/shared";

export interface CreateMeetingMemberRoleRequest {
  name: string;
}

export const createMeetingMemberRole = async (
  request: CreateMeetingMemberRoleRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.post<string>(
    "/meeting-member-roles",
    request,
  );

  return response.data;
};
