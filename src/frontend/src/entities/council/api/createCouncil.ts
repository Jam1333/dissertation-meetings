import { getAxiosInstance } from "@/shared";

export interface CreateCouncilRequest {
  cipher: string;
  name: string;
  address: string;
}

export const createCouncil = async (request: CreateCouncilRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.post<string>("/councils", request);

    return response.data;
}
