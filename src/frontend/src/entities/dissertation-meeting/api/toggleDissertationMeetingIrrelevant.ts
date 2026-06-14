import { getAxiosInstance } from "@/shared";

export const toggleDissertationMeetingIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/dissertation-meetings/${id}/toggle-irrelevant`);
};
