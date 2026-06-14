import { getAxiosInstance } from "@/shared";

export const deleteApplicant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/applicants/${id}`);
};
