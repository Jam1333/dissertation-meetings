import { getAxiosInstance } from "@/shared";
import { MeetingMemberRole } from "../model/types";

export const getMeetingMemberRoleById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<MeetingMemberRole>(
    `/meeting-member-roles/${id}`,
  );

  return response.data;
};
