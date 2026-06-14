import { getAxiosInstance } from "@/shared"

export const deleteSpecialityScienceBranch = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.delete(`/speciality-science-branches/${id}`);
}