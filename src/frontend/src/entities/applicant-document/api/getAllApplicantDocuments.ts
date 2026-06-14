import { getAxiosInstance, PagedList } from "@/shared";
import { ApplicantDocument } from "../model/types";

export interface GetAllApplicantDocumentsRequest {
  searchTerm?: string;
  applicantId?: string;
}

export const getAllApplicantDocuments = async (
  request: GetAllApplicantDocumentsRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<ApplicantDocument>>(
    "/applicant-documents",
    { params: request },
  );

  return response.data;
};
