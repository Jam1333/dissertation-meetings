import { getAxiosInstance } from "@/shared"
import { CouncilMemberRole } from "../model/types";

export const getCouncilMemberRoleById = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.get<CouncilMemberRole>(`/council-member-roles/${id}`);

    return response.data;
}