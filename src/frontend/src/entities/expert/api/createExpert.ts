import { getAxiosInstance } from "@/shared";

export interface CreateExpertRequest {
    name: string;
    surname: string;
    patronymic: string;
    degree?: string;
    phoneNumber?: string;
    address?: string;
}

export const createExpert = async (request: CreateExpertRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.post<string>("/experts", request);

    return response.data;
}