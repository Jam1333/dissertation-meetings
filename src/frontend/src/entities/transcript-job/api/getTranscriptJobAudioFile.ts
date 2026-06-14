import { getAxiosInstance } from "@/shared";

export const getTranscriptJobAudioFile = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(
    `/transcript-jobs/${id}/audio-file`,
    { responseType: "arraybuffer" },
  );

  return new Blob([response.data]);
};
