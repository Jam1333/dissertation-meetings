import { getAxiosInstance } from "@/shared";
import { DissertationMeeting } from "../model/types";

export const getDissertationMeetingById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<DissertationMeeting>(
    `/dissertation-meetings/${id}`,
  );

  return response.data;
};
