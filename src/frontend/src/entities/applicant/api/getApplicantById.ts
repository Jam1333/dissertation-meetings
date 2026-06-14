import { getAxiosInstance } from "@/shared";

export const getApplicantById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(`/applicants/${id}`);

  return response.data;
};
