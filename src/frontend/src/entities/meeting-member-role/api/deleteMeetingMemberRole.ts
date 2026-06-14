import { getAxiosInstance } from "@/shared";

export const deleteMeetingMemberRole = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/meeting-member-roles/${id}`);
};
