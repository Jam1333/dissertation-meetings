import { getAxiosInstance } from "@/shared";

export const deleteApplicantDocument = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/applicant-documents/${id}`);
};
