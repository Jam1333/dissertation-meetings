import { getAxiosInstance } from "@/shared";
import { ApplicantDocument } from "../model/types";

export const getApplicantDocumentById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<ApplicantDocument>(
    `/applicant-documents/${id}`,
  );

  return response.data;
};
