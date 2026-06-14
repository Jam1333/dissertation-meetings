import { getAxiosInstance } from "@/shared";

export interface CreateApplicantRequest {
  degree: string;
  researcherId: string;
}

export const createApplicant = async (request: CreateApplicantRequest) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.post<string>("/applicants", request);

  return response.data;
};
