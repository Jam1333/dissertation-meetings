import { getAxiosInstance } from "@/shared"

export const deleteExpertVoiceSample = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.delete(`/expert-voice-samples/${id}`);
}