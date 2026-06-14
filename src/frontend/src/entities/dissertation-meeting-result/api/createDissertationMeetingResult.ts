import { getAxiosInstance } from "@/shared";

export interface CreateDissertationMeetingResultRequest {
  positiveVotes: number;
  negativeVotes: number;
  dissertationMeetingId: string;
}

export const createDissertationMeetingResult = async (
  request: CreateDissertationMeetingResultRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.post<string>(
    "/dissertation-meeting-results",
    request,
  );

  return response.data;
};
