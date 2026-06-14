import { getAxiosInstance } from "@/shared"

export const toggleExpertVoiceSampleIrrelevant = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.put(`/expert-voice-samples/${id}/toggle-irrelevant`);
}