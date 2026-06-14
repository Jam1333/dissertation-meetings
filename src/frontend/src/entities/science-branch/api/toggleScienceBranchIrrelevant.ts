import { getAxiosInstance } from "@/shared"

export const toggleScienceBranchIrrelevant = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.put(`/science-branches/${id}/toggle-irrelevant`);
}