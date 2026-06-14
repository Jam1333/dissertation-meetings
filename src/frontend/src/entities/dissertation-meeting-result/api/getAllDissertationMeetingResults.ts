import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { DissertationMeetingResult } from "../model/types";

export const getAllDissertationMeetingResults = async (
  request: BaseGetRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<
    PagedList<DissertationMeetingResult>
  >("/dissertation-meeting-results", { params: request });

  return response.data;
};
