import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { DissertationMeeting } from "../model/types";

export interface GetAllDissertationMeetingsRequest extends BaseGetRequest {
  searchTerm?: string;
  applicantId?: string;
  councilSpecialityId?: string;
  councilId?: string;
  includeMembers?: boolean;
  startDateTime?: string;
  endDateTime?: string;
}

export const getAllDissertationMeetings = async (
  request: GetAllDissertationMeetingsRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<DissertationMeeting>>(
    "/dissertation-meetings",
    { params: request },
  );

  return response.data;
};
