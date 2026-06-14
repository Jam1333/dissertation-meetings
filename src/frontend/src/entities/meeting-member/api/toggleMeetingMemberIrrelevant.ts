import { getAxiosInstance } from "@/shared";

export const toggleMeetingMemberIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/meeting-members/${id}/toggle-irrelevant`);
};
