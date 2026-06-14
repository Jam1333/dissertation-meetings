import { getAxiosInstance } from "@/shared";

export const deleteResearcherVoiceSample = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/researcher-voice-samples/${id}`);
};
