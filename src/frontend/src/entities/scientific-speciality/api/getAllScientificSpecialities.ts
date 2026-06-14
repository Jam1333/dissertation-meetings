import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { ScientificSpeciality } from "../model/types";

export interface GetAllScientificSpecialitiesRequest extends BaseGetRequest {
  searchTerm?: string;
  scientificSpecialitiesGroupId?: string;
  includeSpecialityScienceBranches?: boolean;
}

export const getAllScientificSpecialities = async (
  request: GetAllScientificSpecialitiesRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<ScientificSpeciality>>(
    "/scientific-specialities",
    { params: request },
  );

  return response.data;
};
