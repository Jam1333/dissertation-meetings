import { getAxiosInstance } from "@/shared";

export interface CreateScientificSpecialityGroupRequest {
    cipher: string;
    name: string;
    scienceFieldId: string;
}

export const createScientificSpecialityGroup = async (request: CreateScientificSpecialityGroupRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.post<string>("/scientific-specialities-groups", request);

    return response.data;
}