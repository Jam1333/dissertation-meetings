import { getAxiosInstance } from "@/shared";
import { Council } from "../model/types";

export const getCouncilById = async (
  id: string,
  includeMembers?: boolean,
  includeSpecialities?: boolean,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<Council>(`/councils/${id}`, {
    params: { includeMembers, includeSpecialities },
  });

  return response.data;
};
