import { getAxiosInstance } from "@/shared";

export interface UpdateCouncilMemberRoleRequest {
    name: string;
}

export const updateCouncilMemberRole = async (id: string, request: UpdateCouncilMemberRoleRequest) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.put(`/council-member-roles/${id}`, request);
}