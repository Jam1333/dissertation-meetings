import { getAxiosInstance } from "@/shared";

export const toggleTranscriptJobIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/transcript-jobs/${id}/toggle-irrelevant`);
};
