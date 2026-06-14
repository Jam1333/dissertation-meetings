import { getAxiosInstance } from "@/shared";

export const deleteMeetingMember = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/meeting-members/${id}`);
};
