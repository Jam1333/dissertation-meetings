import { getAxiosInstance } from "@/shared"

export const deleteCouncilMemberRole = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.delete(`/council-member-roles/${id}`);
}