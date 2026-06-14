import { getAxiosInstance } from "@/shared";

export const deleteCouncilMember = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/council-members/${id}`);
};
