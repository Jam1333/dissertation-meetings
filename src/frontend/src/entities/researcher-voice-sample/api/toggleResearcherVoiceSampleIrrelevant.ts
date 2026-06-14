import { getAxiosInstance } from "@/shared";

export const toggleResearcherVoiceSampleIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/researcher-voice-samples/${id}/toggle-irrelevant`);
};
