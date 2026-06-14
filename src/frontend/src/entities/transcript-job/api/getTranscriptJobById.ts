import { getAxiosInstance } from "@/shared";
import { TranscriptJob } from "../model/types";

export const getTranscriptJobById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<TranscriptJob>(
    `/transcript-jobs/${id}`,
  );

  return response.data;
};
