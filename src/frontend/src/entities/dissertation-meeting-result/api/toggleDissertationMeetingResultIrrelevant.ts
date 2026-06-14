import { getAxiosInstance } from "@/shared";

export const toggleDissertationMeetingResultIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(
    `/dissertation-meeting-results/${id}/toggle-irrelevant`,
  );
};
