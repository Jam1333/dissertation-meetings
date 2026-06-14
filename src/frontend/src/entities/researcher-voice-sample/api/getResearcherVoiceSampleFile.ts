import { getAxiosInstance } from "@/shared";

export const getResearcherVoiceSampleFile = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(
    `/researcher-voice-samples/${id}/file`,
    { responseType: "arraybuffer" },
  );

  return new Blob([response.data]);
};
