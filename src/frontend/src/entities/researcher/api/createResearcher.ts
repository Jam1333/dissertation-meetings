import { getAxiosInstance } from "@/shared";

export interface CreateResearcherRequest {
    name: string;
    surname: string;
    patronymic: string;
    phoneNumber?: string;
    address?: string;
}

export const createResearcher = async (request: CreateResearcherRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.post<string>("/researchers", request);

    return response.data;
}