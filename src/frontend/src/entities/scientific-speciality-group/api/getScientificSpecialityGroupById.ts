import { getAxiosInstance } from "@/shared";
import { ScientificSpecialityGroup } from "../model/types";

export const getScientificSpecialityGroupById = async (
  id: string,
  includeScientificSpecialities: boolean = false,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<ScientificSpecialityGroup>(
    `/scientific-specialities-groups/${id}`,
    {
      params: { includeScientificSpecialities: includeScientificSpecialities },
    },
  );

  return response.data;
};
