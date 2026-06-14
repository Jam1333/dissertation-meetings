import { getAxiosInstance } from "@/shared";

export interface UpdateApplicantDocumentRequest {
  documentName: string;
}

export const updateApplicantDocument = async (
  id: string,
  request: UpdateApplicantDocumentRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/applicant-documents/${id}`, request);
};
