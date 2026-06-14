import { getAxiosInstance } from "@/shared";

export interface CreateCouncilSpecialityRequest {
    councilId: string;
    specialityScienceBranchId: string;
}

export const createCouncilSpeciality = async (request: CreateCouncilSpecialityRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.post<string>("/council-specialities", request);

    return response.data;
}