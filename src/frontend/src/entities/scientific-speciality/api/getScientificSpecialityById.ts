import { getAxiosInstance } from "@/shared";
import { ScientificSpeciality } from "../model/types";

export const getScientificSpecialityById = async (
  id: string,
  includeSpecialityScienceBranches: boolean = false,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<ScientificSpeciality>(
    `/scientific-specialities/${id}`,
    { params: { includeSpecialityScienceBranches } },
  );

  return response.data;
};
