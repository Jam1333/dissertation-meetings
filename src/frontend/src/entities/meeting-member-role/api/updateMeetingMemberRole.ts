import { getAxiosInstance } from "@/shared";

export interface UpdateMeetingMemberRoleRequest {
  name: string;
}

export const updateMeetingMemberRole = async (
  id: string,
  request: UpdateMeetingMemberRoleRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/meeting-member-roles/${id}`, request);
};
