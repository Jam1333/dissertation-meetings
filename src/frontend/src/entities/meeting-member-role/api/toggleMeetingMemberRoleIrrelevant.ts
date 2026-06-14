import { getAxiosInstance } from "@/shared";

export const toggleMeetingMemberRoleIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/meeting-member-roles/${id}/toggle-irrelevant`);
};
