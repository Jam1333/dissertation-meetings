import { getAxiosInstance } from "@/shared";

export const toggleCouncilMemberIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/council-members/${id}/toggle-irrelevant`);
};
