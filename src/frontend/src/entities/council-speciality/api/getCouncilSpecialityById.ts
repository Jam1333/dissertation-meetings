import { getAxiosInstance } from "@/shared";
import { CouncilSpeciality } from "../model/types";

export const getCouncilSpecialityById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<CouncilSpeciality>(
    `/council-specialities/${id}`,
  );

  return response.data;
};
