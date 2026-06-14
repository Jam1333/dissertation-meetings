import { getAxiosInstance } from "@/shared";

export const toggleApplicantDocumentIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/applicant-documents/${id}/toggle-irrelevant`);
};
