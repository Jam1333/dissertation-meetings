import { getAxiosInstance } from "@/shared";

export const deleteDissertationMeetingResult = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/dissertation-meeting-results/${id}`);
};
