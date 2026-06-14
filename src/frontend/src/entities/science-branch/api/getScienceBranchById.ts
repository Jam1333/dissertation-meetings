import { getAxiosInstance } from "@/shared"

export const getScienceBranchById = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    const response = await axiosInstance.get(`/science-branches/${id}`);

    return response.data;
}