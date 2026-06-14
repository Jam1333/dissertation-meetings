import { getAxiosInstance } from "@/shared";

export const getTranscriptJobTranscriptFile = async (
  id: string,
  isDebug?: boolean,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(
    `/transcript-jobs/${id}/transcript-file`,
    { params: { isDebug }, responseType: "arraybuffer" },
  );

  return new Blob([response.data]);
};
