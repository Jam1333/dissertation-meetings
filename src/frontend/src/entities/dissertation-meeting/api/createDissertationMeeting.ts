import { getAxiosInstance } from "@/shared";

export interface CreateDissertationMeetingRequest {
  topic: string;
  dissertationType: string;
  defencePlace: string;
  applicantId: string;
  councilSpecialityId: string;
  defenceDateTime: string;
}

export const createDissertationMeeting = async (
  request: CreateDissertationMeetingRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.post<string>(
    "/dissertation-meetings",
    request,
  );

  return response.data;
};
