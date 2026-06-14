import { getAxiosInstance } from "@/shared";
import { ScienceField } from "../model/types";

export const getScienceFieldById = async (
  id: string,
  includeScientificSpecialitiesGroups: boolean = false
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<ScienceField>(
    `/science-fields/${id}`,
    {
      params: {
        includeScientificSpecialitiesGroups:
          includeScientificSpecialitiesGroups,
      },
    }
  );

  return response.data;
};
