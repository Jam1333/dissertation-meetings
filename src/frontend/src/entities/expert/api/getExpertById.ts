import { getAxiosInstance } from "@/shared";
import { Expert } from "../model/types";

export const getExpertById = async (
  id: string,
  includeVoiceSample: boolean = false,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<Expert>(`/experts/${id}`, {
    params: { includeVoiceSample },
  });

  return response.data;
};
