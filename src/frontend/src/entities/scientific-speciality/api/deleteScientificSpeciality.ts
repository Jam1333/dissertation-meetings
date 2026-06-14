import { getAxiosInstance } from "@/shared"

export const deleteScientificSpeciality = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.delete(`/scientific-specialities/${id}`);
}