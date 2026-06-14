import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { ExpertVoiceSample } from "../model/types";

export interface GetAllExpertVoiceSamples extends BaseGetRequest {
  expertId: string;
}

export const getAllExpertVoiceSamples = async (
  request: GetAllExpertVoiceSamples,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<ExpertVoiceSample>>(
    "/expert-voice-samples",
    { params: request },
  );

  return response.data;
};
