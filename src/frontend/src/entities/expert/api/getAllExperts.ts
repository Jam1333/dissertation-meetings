import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { Expert } from "../model/types";

export interface GetAllExpertsRequest extends BaseGetRequest {
    searchTerm?: string;
    includeVoiceSamples?: boolean;
}

export const getAllExperts = async (request: GetAllExpertsRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.get<PagedList<Expert>>("/experts", {params: request});

    return response.data;
}