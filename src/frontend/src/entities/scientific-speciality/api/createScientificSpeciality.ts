import { getAxiosInstance } from "@/shared";

export interface CreateScientificSpecialtiyRequest {
    cipher: string;
    name: string;
    scientificSpecialitiesGroupId: string;
}

export const createScientificSpeciality = async (request: CreateScientificSpecialtiyRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.post<string>("/scientific-specialities", request);

    return response.data;
}
