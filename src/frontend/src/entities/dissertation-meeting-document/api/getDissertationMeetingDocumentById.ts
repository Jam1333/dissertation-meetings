import { getAxiosInstance } from "@/shared";
import { DissertationMeetingDocument } from "../model/types";

export const getDissertationMeetingDocumentById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<DissertationMeetingDocument>(
    `/dissertation-meeting-documents/${id}`,
  );

  return response.data;
};
