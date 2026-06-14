import { getAxiosInstance } from "@/shared";
import { ResearcherVoiceSample } from "../model/types";

export const getResearcherVoiceSampleById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<ResearcherVoiceSample>(
    `/researcher-voice-samples/${id}`,
  );

  return response.data;
};
