import { getAxiosInstance } from "@/shared";

export const deleteScientificSpecialityGroup = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/scientific-specialities-groups/${id}`);
};
