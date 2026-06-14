import { getAxiosInstance } from "@/shared";
import { SpecialityScienceBranch } from "../model/types";

export const getSpecialityScienceBranchById = async (
  id: string,
  includeEntities: boolean,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<SpecialityScienceBranch>(
    `/speciality-science-branches/${id}`,
    { params: { includeEntities } },
  );

  return response.data;
};
