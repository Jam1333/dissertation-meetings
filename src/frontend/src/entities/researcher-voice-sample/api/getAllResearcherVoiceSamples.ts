import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { ResearcherVoiceSample } from "../model/types";

export interface GetAllResearcherVoiceSamples extends BaseGetRequest {
  researcherId: string;
}

export const getAllResearcherVoiceSamples = async (
  request: GetAllResearcherVoiceSamples,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<ResearcherVoiceSample>>(
    "/researcher-voice-samples",
    { params: request },
  );

  return response.data;
};
