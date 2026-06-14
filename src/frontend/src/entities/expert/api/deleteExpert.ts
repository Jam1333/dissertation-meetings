import { getAxiosInstance } from "@/shared";

export const deleteExpert = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/experts/${id}`);
};
