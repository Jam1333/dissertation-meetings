import { getAxiosInstance } from "@/shared";

export interface CreateCouncilMemberRoleRequest {
    name: string;
}

export const createCouncilMemberRole = async (request: CreateCouncilMemberRoleRequest) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.post<string>("/council-member-roles", request);

    return response.data;
}