import { getAxiosInstance } from "@/shared";

export const getApplicantDocumentFile = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(`/applicant-documents/${id}/file`, {
    responseType: "blob",
  });

  return new Blob([response.data]);
};
