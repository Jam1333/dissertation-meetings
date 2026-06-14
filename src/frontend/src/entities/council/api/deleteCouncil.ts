import { getAxiosInstance } from "@/shared";

export const deleteCouncil = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/councils/${id}`);
};
