import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { TranscriptJob } from "../model/types";

export interface GetAllTranscriptJobsRequest extends BaseGetRequest {
  searchTerm?: string;
  dissertationMeetingId?: string;
}

export const getAllTranscriptJobs = async (
  request: GetAllTranscriptJobsRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<TranscriptJob>>(
    "/transcript-jobs",
    { params: request },
  );

  return response.data;
};
