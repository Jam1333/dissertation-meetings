import { getAxiosInstance } from "@/shared"

export const toggleCouncilSpecialityIrrelevant = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.put(`/council-specialities/${id}/toggle-irrelevant`);
}