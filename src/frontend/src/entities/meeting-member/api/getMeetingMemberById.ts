import { getAxiosInstance } from "@/shared";
import { MeetingMember } from "../model/types";

export const getMeetingMemberById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<MeetingMember>(
    `/meeting-members/${id}`,
  );

  return response.data;
};
