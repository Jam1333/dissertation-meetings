import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { SpecialityScienceBranch } from "../model/types";

export interface GetAllSpecialityScienceBranchesRequest extends BaseGetRequest {
  scientificSpecialityId?: string;
  scienceBranchId?: string;
  includeEntities?: boolean;
}

export const getAllSpecialityScienceBranches = async (
  request: GetAllSpecialityScienceBranchesRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<SpecialityScienceBranch>>(
    "/speciality-science-branches",
    {
      params: request,
    },
  );

  return response.data;
};
