import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { Researcher } from "../model/types";

export interface GetAllResearchersRequest extends BaseGetRequest {
    searchTerm?: string;
    includeVoiceSamples?: boolean;
}

export const getAllResearchers = async (request: GetAllResearchersRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.get<PagedList<Researcher>>("/researchers", {params: request});

    return response.data;
}