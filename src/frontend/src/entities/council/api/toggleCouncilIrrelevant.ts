import { getAxiosInstance } from "@/shared";

export const toggleCouncilIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/councils/${id}/toggle-irrelevant`);
};
