import { getAxiosInstance } from "@/shared";

export interface CreateApplicantDocumentRequest {
  documentName: string;
  file: Blob;
  applicantId: string;
}

export const createApplicantDocument = async (
  request: CreateApplicantDocumentRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const formData = new FormData();

  formData.append("DocumentName", request.documentName);
  formData.append("File", request.file);
  formData.append("ApplicantId", request.applicantId);

  const response = await axiosInstance.post<string>(
    "/applicant-documents",
    formData,
  );

  return response.data;
};
