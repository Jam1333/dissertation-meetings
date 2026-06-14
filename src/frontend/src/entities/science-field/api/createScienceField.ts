import { getAxiosInstance } from "@/shared";

export interface CreateScienceFieldRequest {
  cipher: string;
  name: string;
}

export const createScienceField = async (
  request: CreateScienceFieldRequest
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.post<string>("/science-fields", request);

  return response.data;
};
