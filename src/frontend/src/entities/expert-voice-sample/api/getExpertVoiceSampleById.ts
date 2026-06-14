import { getAxiosInstance } from "@/shared";
import { ExpertVoiceSample } from "../model/types";

export const getExpertVoiceSampleById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<ExpertVoiceSample>(
    `/expert-voice-samples/${id}`,
  );

  return response.data;
};
