import { getAxiosInstance } from "@/shared";

export const toggleScientificSpecialityGroupIrrelevant = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(
    `/scientific-specialities-groups/${id}/toggle-irrelevant`,
  );
};
