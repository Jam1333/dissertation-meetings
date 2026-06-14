import { getAxiosInstance } from "@/shared"

export const deleteScienceBranch = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.delete(`/science-branches/${id}`);
}