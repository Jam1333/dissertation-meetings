import { getAxiosInstance } from "@/shared";

export const toggleApplicantIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/applicants/${id}/toggle-irrelevant`);
};
