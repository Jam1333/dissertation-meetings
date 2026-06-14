import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { ScientificSpecialityGroup } from "../model/types";

export interface GetAllScientificSpecialityGroupsRequest extends BaseGetRequest {
  searchTerm?: string;
  scienceFieldId?: string;
  includeScientificSpecialities?: boolean;
}

export const getAllScientificSpecialityGroups = async (
  request: GetAllScientificSpecialityGroupsRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<
    PagedList<ScientificSpecialityGroup>
  >("/scientific-specialities-groups", { params: request });

  return response.data;
};
