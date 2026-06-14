import { getAxiosInstance } from "@/shared";

export const toggleResearcherIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/researchers/${id}/toggle-irrelevant`);
};
