import { getAxiosInstance } from "@/shared";

export const getExpertVoiceSampleFile = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(`/expert-voice-samples/${id}/file`, {
    responseType: "arraybuffer",
  });

  return new Blob([response.data]);
};
