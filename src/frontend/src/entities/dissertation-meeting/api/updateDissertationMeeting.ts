import { getAxiosInstance } from "@/shared";

export interface UpdateDissertationMeetingRequest {
  topic: string;
  dissertationType: string;
  defencePlace: string;
  defenceDateTime: string;
}

export const updateDissertationMeeting = async (
  id: string,
  request: UpdateDissertationMeetingRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/dissertation-meetings/${id}`, request);
};
