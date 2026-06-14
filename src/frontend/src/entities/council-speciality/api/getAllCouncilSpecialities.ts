import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { CouncilSpeciality } from "../model/types";

export interface GetAllCouncilSpecialitiesRequest extends BaseGetRequest {
  councilId?: string;
  specialityScienceBranchId?: string;
}

export const getAllCouncilSpecialities = async (
  request: GetAllCouncilSpecialitiesRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<CouncilSpeciality>>(
    "/council-specialities",
    { params: request },
  );

  return response.data;
};
