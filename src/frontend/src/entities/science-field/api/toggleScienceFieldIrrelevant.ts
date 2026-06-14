import { getAxiosInstance } from "@/shared";

export const toggleScienceFieldIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/science-fields/${id}/toggle-irrelevant`);
};
