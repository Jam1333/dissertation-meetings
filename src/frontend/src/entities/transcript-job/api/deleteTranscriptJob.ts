import { getAxiosInstance } from "@/shared";

export const deleteTranscriptJob = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/transcript-jobs/${id}`);
};
