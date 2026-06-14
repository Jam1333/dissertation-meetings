import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { ScienceBranch } from "../model/types";

export interface GetAllScienceBranchesRequest extends BaseGetRequest {
  searchTerm?: string;
}

export const getAllScienceBranches = async (
  request: GetAllScienceBranchesRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<ScienceBranch>>(
    "/science-branches",
    { params: request },
  );

  return response.data;
};
