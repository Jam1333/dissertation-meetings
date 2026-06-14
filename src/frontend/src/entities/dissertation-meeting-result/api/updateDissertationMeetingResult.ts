import { getAxiosInstance } from "@/shared";

export interface UpdateDissertationMeetingResultRequest {
  positiveVotes: number;
  negativeVotes: number;
}

export const updateDissertationMeetingResult = async (
  id: string,
  request: UpdateDissertationMeetingResultRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/dissertation-meeting-results/${id}`, request);
};
