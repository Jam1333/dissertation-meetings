import { getAxiosInstance } from "@/shared";

export const deleteCouncilSpeciality = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.delete(`/council-specialities/${id}`);
};
