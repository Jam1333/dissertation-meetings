import { getAxiosInstance } from "@/shared"

export const toggleScientificSpecialityIrrelevant = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.put(`/scientific-specialities/${id}/toggle-irrelevant`);
}