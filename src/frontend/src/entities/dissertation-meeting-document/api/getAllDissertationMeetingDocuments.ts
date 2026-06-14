import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { DissertationMeetingDocument } from "../model/types";

export interface GetAllDissertationMeetingDocumentsRequest extends BaseGetRequest {
  searchTerm?: string;
  dissertationMeetingId?: string;
}

export const getAllDissertationMeetingDocuments = async (
  request: GetAllDissertationMeetingDocumentsRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<
    PagedList<DissertationMeetingDocument>
  >("/dissertation-meeting-documents", { params: request });

  return response.data;
};
