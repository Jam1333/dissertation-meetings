import { getAxiosInstance } from "@/shared";

export interface UpdateScientificSpecialityRequest {
    name: string;
}

export const updateScientificSpeciality = async (id: string, request: UpdateScientificSpecialityRequest) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.put(`/scientific-specialities/${id}`, request);
}