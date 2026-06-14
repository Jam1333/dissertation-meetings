import { getAxiosInstance } from "@/shared";
import { Researcher } from "../model/types";

export const getResearcherById = async (
  id: string,
  includeVoiceSample: boolean = false,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<Researcher>(`/researchers/${id}`, {
    params: { includeVoiceSample },
  });

  return response.data;
};
