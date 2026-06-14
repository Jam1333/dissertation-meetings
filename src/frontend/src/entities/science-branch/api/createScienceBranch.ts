import { getAxiosInstance } from "@/shared";

export interface CreateScienceBranchRequest {
    name: string;
}

export const createScienceBranch = async (request: CreateScienceBranchRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.post<string>("/science-branches", request);

    return response.data;
}