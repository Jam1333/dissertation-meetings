import { getAxiosInstance } from "@/shared";

export const deleteDissertationMeeting = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/dissertation-meetings/${id}`);
};
