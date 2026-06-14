import { getAxiosInstance } from "@/shared";

export const toggleSpecialityScienceBranchIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(
    `/speciality-science-branches/${id}/toggle-irrelevant`,
  );
};
