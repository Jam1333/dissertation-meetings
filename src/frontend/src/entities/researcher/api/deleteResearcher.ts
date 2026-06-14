import { getAxiosInstance } from "@/shared";

export const deleteResearcher = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/researchers/${id}`);
};
