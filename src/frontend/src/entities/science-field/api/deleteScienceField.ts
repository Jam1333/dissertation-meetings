import { getAxiosInstance } from "@/shared"

export const deleteScienceField = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.delete(`/science-fields/${id}`);
}