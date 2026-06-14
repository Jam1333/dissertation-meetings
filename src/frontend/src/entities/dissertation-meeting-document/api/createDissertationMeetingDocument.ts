import { getAxiosInstance } from "@/shared";

export interface CreateDissertationMeetingDocumentRequest {
  documentName: string;
  file: Blob;
  dissertationMeetingId: string;
}

export const createDissertationMeetingDocument = async ({
  documentName,
  file,
  dissertationMeetingId,
}: CreateDissertationMeetingDocumentRequest) => {
  const axiosInstance = await getAxiosInstance();

  const formData = new FormData();

  formData.append("DocumentName", documentName);
  formData.append("File", file);
  formData.append("DissertationMeetingId", dissertationMeetingId);

  const response = await axiosInstance.post<string>(
    "/dissertation-meeting-documents",
    formData,
  );

  return response.data;
};
