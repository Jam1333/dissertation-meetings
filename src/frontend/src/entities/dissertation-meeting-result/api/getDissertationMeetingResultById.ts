import { getAxiosInstance } from "@/shared";
import { DissertationMeetingResult } from "../model/types";

export const getDissertationMeetingResultById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<DissertationMeetingResult>(
    `/dissertation-meeting-results/${id}`,
  );

  return response.data;
};
