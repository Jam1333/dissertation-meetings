import { getAxiosInstance } from "@/shared";

export interface UpdateDissertationMeetingDocumentRequest {
    documentName: string;
}

export const updateDissertationMeetingDocument = async (id: string, request: UpdateDissertationMeetingDocumentRequest) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.put(`/dissertation-meeting-documents/${id}`, request);
}