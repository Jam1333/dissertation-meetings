import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { Applicant } from "../model/types";

export interface GetAllApplicantsRequest extends BaseGetRequest {
  searchTerm?: string;
  researcherId?: string;
  includeApplicantDocuments?: boolean;
}

export const getAllApplicants = async (request: GetAllApplicantsRequest) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<Applicant>>(
    "/applicants",
    { params: request },
  );

  return response.data;
};
