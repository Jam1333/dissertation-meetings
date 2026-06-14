import { getAxiosInstance } from "@/shared";

export interface UpdateMeetingMemberRequest {
  participationStatus: string;
  presenceStatus: string;
}

export const updateMeetingMember = async (
  id: string,
  request: UpdateMeetingMemberRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/meeting-members/${id}`, request);
};
