import { getAxiosInstance } from "@/shared"

export const toggleCouncilMemberRoleIrrelevant = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.put(`/council-member-roles/${id}/toggle-irrelevant`);
}