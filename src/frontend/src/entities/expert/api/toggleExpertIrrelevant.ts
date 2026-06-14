import { getAxiosInstance } from "@/shared";

export const toggleExpertIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/experts/${id}/toggle-irrelevant`);
};
